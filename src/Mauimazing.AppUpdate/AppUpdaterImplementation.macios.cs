using System.Diagnostics.CodeAnalysis;
using StoreKit;

namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation
{
	private static readonly HttpClient _httpClient = new(new NSUrlSessionHandler { DisableCaching = true });

	private static readonly TimeSpan _storefrontTimeout = TimeSpan.FromSeconds(2);

	public bool IsSupported => true;

	private static async partial Task<AppUpdateInfo> CheckForUpdateOnPlatformAsync(CancellationToken cancellationToken)
	{
		var answer = await AskAppStoreAsync(cancellationToken).ConfigureAwait(false);

		return answer.Info;
	}

	private static async partial Task StartUpdateOnPlatformAsync(CancellationToken cancellationToken)
	{
		var answer = await AskAppStoreAsync(cancellationToken).ConfigureAwait(false);
		using var page = new NSUrl(answer.GetPageOfUpdate().AbsoluteUri);

		var isOpen = await MainThread.InvokeOnMainThreadAsync(() =>
		{
			cancellationToken.ThrowIfCancellationRequested();

			return UIApplication.SharedApplication.OpenUrlAsync(page, new UIApplicationOpenUrlOptions()).WaitAsync(cancellationToken);
		}).ConfigureAwait(false);

		if (!isOpen)
		{
			throw new AppUpdateException(AppUpdateError.StoreUnavailable, "The App Store app couldn't be opened on this device.");
		}
	}

	private static partial Task DownloadUpdateOnPlatformAsync(IProgress<double>? progress, CancellationToken cancellationToken) =>
		Task.FromException(new FeatureNotSupportedException("The App Store has no flexible update. An app can only open its page in the App Store."));

	private static partial Task InstallUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.FromException(new FeatureNotSupportedException("The App Store has no flexible update. An app can only open its page in the App Store."));

	private static async Task<AppStoreAnswer> AskAppStoreAsync(CancellationToken cancellationToken)
	{
		var storefront = await AppStorefront.GetCodeAsync(GetStorefront, _storefrontTimeout, cancellationToken).ConfigureAwait(false);

		var query = new AppStoreQuery(
			BundleId: AppInfo.Current.PackageName,
			InstalledVersion: AppInfo.Current.VersionString,
			OSVersion: await MainThread.InvokeOnMainThreadAsync(GetOSVersion).ConfigureAwait(false),
			Country: AppStoreCountry.GetCode(storefront, NSLocale.CurrentLocale.CountryCode),
			IsMac: IsMac);

		return await AppStoreLookup.AskAsync(_httpClient, query, DateTimeOffset.UtcNow, cancellationToken).ConfigureAwait(false);
	}

	[SuppressMessage("Interoperability", "CA1422:Validate platform compatibility", Justification = "The replacement of iOS 18 exists in Swift only.")]
	private static string? GetStorefront() => SKPaymentQueue.DefaultQueue.Storefront?.CountryCode;
}

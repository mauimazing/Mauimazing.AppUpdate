namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation
{
	public bool IsSupported => false;

	private static partial Task<AppUpdateInfo> CheckForUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.FromException<AppUpdateInfo>(new FeatureNotSupportedException("The plugin asks no app store on this platform."));

	private static partial Task StartUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.FromException(new FeatureNotSupportedException("The plugin asks no app store on this platform."));

	private static partial Task DownloadUpdateOnPlatformAsync(IProgress<double>? progress, CancellationToken cancellationToken) =>
		Task.FromException(new FeatureNotSupportedException("The App Store has no flexible update. An app can only open its page in the App Store."));

	private static partial Task InstallUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.FromException(new FeatureNotSupportedException("The App Store has no flexible update. An app can only open its page in the App Store."));
}

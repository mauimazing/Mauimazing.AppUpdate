using Android.Content.PM;
using Android.Gms.Extensions;
using Xamarin.Google.Android.Play.Core.AppUpdate;
using Xamarin.Google.Android.Play.Core.AppUpdate.Install.Model;
using PlayUpdateInfo = Xamarin.Google.Android.Play.Core.AppUpdate.AppUpdateInfo;

namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation
{
	private const string PlayStorePackageName = "com.android.vending";

	public bool IsSupported
	{
		get
		{
			try
			{
				return Android.App.Application.Context.PackageManager is { } packageManager
					&& GetApplicationInfo(packageManager, PlayStorePackageName) is { Enabled: true };
			}
			catch (Java.Lang.Throwable)
			{
				return false;
			}
		}
	}

	private static async partial Task<AppUpdateInfo> CheckForUpdateOnPlatformAsync(CancellationToken cancellationToken)
	{
		var manager = AppUpdateManagerFactory.Create(Android.App.Application.Context);
		using var update = await RequestUpdateAsync(manager, cancellationToken).ConfigureAwait(false);

		return CreateInfo(update);
	}

	private static async partial Task StartUpdateOnPlatformAsync(CancellationToken cancellationToken)
	{
		var manager = AppUpdateManagerFactory.Create(Android.App.Application.Context);
		using var update = await RequestUpdateAsync(manager, cancellationToken).ConfigureAwait(false);

		GooglePlayUpdate.ThrowIfNotStartable(CreateInfo(update));

		var screen = await MainThread.InvokeOnMainThreadAsync(() =>
		{
			cancellationToken.ThrowIfCancellationRequested();

			return GooglePlayScreen.Open(manager, update, AppUpdateType.Immediate);
		}).ConfigureAwait(false);

		GooglePlayUpdate.ThrowIfNotCompleted(await screen.WaitForResultAsync(cancellationToken).ConfigureAwait(false));
	}

	private static async partial Task DownloadUpdateOnPlatformAsync(IProgress<double>? progress, CancellationToken cancellationToken)
	{
		var manager = AppUpdateManagerFactory.Create(Android.App.Application.Context);
		var download = new GooglePlayDownload(progress);
		var listener = new GooglePlayDownloadListener(download);

		manager.RegisterListener(listener);

		try
		{
			using var update = await RequestUpdateAsync(manager, cancellationToken).ConfigureAwait(false);
			var info = CreateInfo(update);

			var screen = await MainThread.InvokeOnMainThreadAsync(() =>
			{
				cancellationToken.ThrowIfCancellationRequested();

				if (download.TryJoin((GooglePlayInstallStatus)update.InstallStatus(), update.BytesDownloaded(), update.TotalBytesToDownload()))
				{
					return null;
				}

				GooglePlayUpdate.ThrowIfNotDownloadable(info);
				download.Restart();

				return GooglePlayScreen.Open(manager, update, AppUpdateType.Flexible);
			}).ConfigureAwait(false);

			if (screen is not null)
			{
				GooglePlayUpdate.ThrowIfNotCompleted(await screen.WaitForResultAsync(cancellationToken).ConfigureAwait(false));
			}

			await download.WaitForEndAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			manager.UnregisterListener(listener);
		}
	}

	private static async partial Task InstallUpdateOnPlatformAsync(CancellationToken cancellationToken)
	{
		var manager = AppUpdateManagerFactory.Create(Android.App.Application.Context);

		using (var update = await RequestUpdateAsync(manager, cancellationToken).ConfigureAwait(false))
		{
			GooglePlayUpdate.ThrowIfNotInstallable((GooglePlayInstallStatus)update.InstallStatus());
		}

		cancellationToken.ThrowIfCancellationRequested();

		try
		{
			await manager.CompleteUpdate().AsAsync().WaitAsync(cancellationToken).ConfigureAwait(false);
		}
		catch (Java.Lang.Throwable throwable)
		{
			throw GooglePlayFailure.CreateException(throwable);
		}
	}

	private static async Task<PlayUpdateInfo> RequestUpdateAsync(IAppUpdateManager manager, CancellationToken cancellationToken)
	{
		try
		{
			return await manager.GetAppUpdateInfo()
				.AsAsync<PlayUpdateInfo>()
				.WaitAsync(cancellationToken)
				.ConfigureAwait(false);
		}
		catch (Java.Lang.Throwable throwable)
		{
			throw GooglePlayFailure.CreateException(throwable);
		}
	}

	private static AppUpdateInfo CreateInfo(PlayUpdateInfo update) =>
		GooglePlayUpdate.CreateInfo(
			availability: update.UpdateAvailability(),
			installStatus: (GooglePlayInstallStatus)update.InstallStatus(),
			versionCode: update.AvailableVersionCode(),
			stalenessDays: update.ClientVersionStalenessDays()?.IntValue(),
			priority: update.UpdatePriority(),
			isImmediateAllowed: update.IsUpdateTypeAllowed(AppUpdateType.Immediate),
			isFlexibleAllowed: update.IsUpdateTypeAllowed(AppUpdateType.Flexible),
			isInstalledByPlayStore: IsInstalledByPlayStore());

	private static bool IsInstalledByPlayStore()
	{
		var context = Android.App.Application.Context;

		if (context.PackageManager is not { } packageManager || context.PackageName is not { } packageName)
		{
			return false;
		}

		var installer = OperatingSystem.IsAndroidVersionAtLeast(30)
			? packageManager.GetInstallSourceInfo(packageName).InstallingPackageName
			: packageManager.GetInstallerPackageName(packageName);

		return installer == PlayStorePackageName;
	}

	private static ApplicationInfo? GetApplicationInfo(PackageManager packageManager, string packageName) =>
		OperatingSystem.IsAndroidVersionAtLeast(33)
			? packageManager.GetApplicationInfo(packageName, PackageManager.ApplicationInfoFlags.Of(0))
			: packageManager.GetApplicationInfo(packageName, default(PackageInfoFlags));
}

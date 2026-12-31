using System.Globalization;

namespace Mauimazing.AppUpdate;

internal static class GooglePlayUpdate
{
	private const int ResultAccepted = -1;

	private const int ResultDeclined = 0;

	private const int ErrorApiNotAvailable = -3;

	private const int ErrorInstallUnavailable = -5;

	private const int ErrorInstallNotAllowed = -6;

	private const int ErrorDownloadNotPresent = -7;

	private const int ErrorPlayStoreNotFound = -9;

	private const int ErrorAppNotOwned = -10;

	private const int UpdateNotAvailable = 1;

	private const int UpdateAvailable = 2;

	private const int UpdateTriggeredByApp = 3;

	public static AppUpdateInfo CreateInfo(
		int availability,
		GooglePlayInstallStatus installStatus,
		int versionCode,
		int? stalenessDays,
		int priority,
		bool isImmediateAllowed,
		bool isFlexibleAllowed,
		bool isInstalledByPlayStore)
	{
		if (availability == UpdateNotAvailable && installStatus != GooglePlayInstallStatus.Downloaded)
		{
			return isInstalledByPlayStore
				? new AppUpdateInfo { Status = AppUpdateStatus.UpToDate }
				: throw new AppUpdateException(
					AppUpdateError.AppNotFound,
					"Google Play has no update, and this build of the app didn't come from Google Play. Google Play gives the same answer for an app that it doesn't know.");
		}

		var status = GetStatus(availability, installStatus);

		return new AppUpdateInfo
		{
			Status = status,
			AvailableBuild = versionCode > 0 ? versionCode.ToString(CultureInfo.InvariantCulture) : null,
			DaysAvailable = stalenessDays,
			Priority = status == AppUpdateStatus.Available ? priority : null,
			IsImmediateAllowed = isImmediateAllowed,
			IsFlexibleAllowed = isFlexibleAllowed,
		};
	}

	public static void ThrowIfNotStartable(AppUpdateInfo info)
	{
		ThrowIfUpToDate(info);

		if (!info.IsImmediateAllowed)
		{
			throw new AppUpdateException(
				AppUpdateError.UpdateNotAllowed,
				$"Google Play doesn't allow an immediate update right now. Check {nameof(AppUpdateInfo)}.{nameof(AppUpdateInfo.IsImmediateAllowed)} first.");
		}
	}

	public static void ThrowIfNotDownloadable(AppUpdateInfo info)
	{
		ThrowIfUpToDate(info);

		if (!info.IsFlexibleAllowed)
		{
			throw new AppUpdateException(
				AppUpdateError.UpdateNotAllowed,
				$"Google Play doesn't allow a flexible update right now. Check {nameof(AppUpdateInfo)}.{nameof(AppUpdateInfo.IsFlexibleAllowed)} first.");
		}
	}

	public static void ThrowIfNotCompleted(int? resultCode)
	{
		switch (resultCode)
		{
			case ResultAccepted:
				return;

			case ResultDeclined:
				throw new OperationCanceledException("The user declined the update.");

			case null:
				throw new AppUpdateException(AppUpdateError.Unknown, "The screen of Google Play closed without a result.");

			default:
				throw new AppUpdateException(AppUpdateError.Unknown, $"Google Play couldn't run the update. (Google Play result {resultCode})");
		}
	}

	public static bool IsReadyToInstall(GooglePlayInstallStatus installStatus) =>
		installStatus is GooglePlayInstallStatus.Downloaded or GooglePlayInstallStatus.Installing;

	public static void ThrowIfNotInstallable(GooglePlayInstallStatus installStatus)
	{
		if (!IsReadyToInstall(installStatus))
		{
			throw new AppUpdateException(
				AppUpdateError.UpdateNotDownloaded,
				$"The update isn't downloaded. Call {nameof(IAppUpdater.DownloadUpdateAsync)} first. (Google Play install status {(int)installStatus})");
		}
	}

	public static AppUpdateException CreateException(int errorCode, Exception? cause)
	{
		var (error, text) = errorCode switch
		{
			ErrorAppNotOwned => (
				AppUpdateError.AppNotFound,
				"Google Play doesn't know this app. The build has to come from Google Play, and the Google Account on the device must have installed the app from there."),

			ErrorInstallUnavailable => (
				AppUpdateError.UpdateNotAllowed,
				"Google Play doesn't offer the update to this user or on this device."),

			ErrorInstallNotAllowed => (
				AppUpdateError.UpdateNotAllowed,
				"Google Play doesn't allow the update in the current state of the device, for example because of a low battery or too little storage."),

			ErrorDownloadNotPresent => (
				AppUpdateError.UpdateNotDownloaded,
				"The update isn't downloaded."),

			ErrorApiNotAvailable => (
				AppUpdateError.StoreUnavailable,
				"The In-App Updates API of Google Play isn't available on this device."),

			ErrorPlayStoreNotFound => (
				AppUpdateError.StoreUnavailable,
				"The Play Store isn't installed, or it isn't the official version."),

			_ => (
				AppUpdateError.Unknown,
				"Google Play reported an error."),
		};

		return new AppUpdateException(error, $"{text} (Google Play error code {errorCode})", cause);
	}

	public static AppUpdateException CreateNoAnswerException(Exception cause) =>
		new(AppUpdateError.StoreUnavailable, $"The Play Store doesn't answer. ({cause.GetType().Name}: {cause.Message})", cause);

	private static void ThrowIfUpToDate(AppUpdateInfo info)
	{
		if (info.Status == AppUpdateStatus.UpToDate)
		{
			throw new AppUpdateException(AppUpdateError.UpdateNotAvailable, "Google Play has no update for this app.");
		}
	}

	private static AppUpdateStatus GetStatus(int availability, GooglePlayInstallStatus installStatus) => availability switch
	{
		_ when installStatus == GooglePlayInstallStatus.Downloaded => AppUpdateStatus.Downloaded,
		UpdateAvailable => AppUpdateStatus.Available,
		UpdateTriggeredByApp => AppUpdateStatus.InProgress,
		_ => throw new AppUpdateException(AppUpdateError.Unknown, $"Google Play couldn't say whether it has an update. (availability {availability})"),
	};
}

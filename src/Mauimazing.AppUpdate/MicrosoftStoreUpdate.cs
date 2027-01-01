namespace Mauimazing.AppUpdate;

internal static class MicrosoftStoreUpdate
{
	private const uint ErrorNoStoreAssociation = 0x803F6107;

	private const uint ErrorServerExecutionFailed = 0x80080005;

	private const uint ErrorServerStopping = 0x80080008;

	private const uint ErrorServiceDisabled = 0x80070422;

	private const uint ErrorRpcServerUnavailable = 0x800706BA;

	private const uint ErrorRpcCallFailed = 0x800706BE;

	private const uint ErrorDeviceOffline = 0x803F700C;

	private const uint ErrorDeviceOfflineForProduct = 0x803F9008;

	private const uint ErrorDeviceOfflineForLicense = 0x803F9009;

	private const uint FirstNetworkError = 0x80072EE0;

	private const uint LastNetworkError = 0x80072FFF;

	public static AppUpdateInfo CreateInfo(IReadOnlyCollection<bool> mandatoryFlags, bool isSignedByStore)
	{
		if (mandatoryFlags.Count > 0)
		{
			return new AppUpdateInfo
			{
				Status = AppUpdateStatus.Available,
				IsMandatory = mandatoryFlags.Contains(true),
				IsImmediateAllowed = true,
				IsFlexibleAllowed = true,
			};
		}

		return isSignedByStore
			? new AppUpdateInfo { Status = AppUpdateStatus.UpToDate }
			: throw new AppUpdateException(
				AppUpdateError.AppNotFound,
				"The Microsoft Store has no update, and the package of the app didn't come from the Microsoft Store.");
	}

	public static void ThrowIfUpToDate(AppUpdateInfo info)
	{
		if (info.Status == AppUpdateStatus.UpToDate)
		{
			throw new AppUpdateException(AppUpdateError.UpdateNotAvailable, "The Microsoft Store has no update for this app.");
		}
	}

	public static void ThrowIfNotCompleted(MicrosoftStoreUpdateState state)
	{
		switch (state)
		{
			case MicrosoftStoreUpdateState.Completed:
				return;

			case MicrosoftStoreUpdateState.Canceled:
				throw new OperationCanceledException("The user declined the update.");

			case MicrosoftStoreUpdateState.ErrorLowBattery:
				throw CreateStateException(AppUpdateError.UpdateNotAllowed, "The Microsoft Store doesn't run the update because of a low battery.", state);

			case MicrosoftStoreUpdateState.ErrorWiFiRecommended or MicrosoftStoreUpdateState.ErrorWiFiRequired:
				throw CreateStateException(AppUpdateError.UpdateNotAllowed, "The Microsoft Store doesn't download the update without a Wi-Fi connection.", state);

			default:
				throw CreateStateException(AppUpdateError.Unknown, "The Microsoft Store couldn't run the update.", state);
		}
	}

	public static AppUpdateException CreateException(Exception cause)
	{
		var errorCode = unchecked((uint)cause.HResult);

		var (error, text) = errorCode switch
		{
			ErrorNoStoreAssociation => (
				AppUpdateError.AppNotFound,
				"The Microsoft Store doesn't know this app. The package has to come from the Microsoft Store."),

			ErrorDeviceOffline or ErrorDeviceOfflineForProduct or ErrorDeviceOfflineForLicense or (>= FirstNetworkError and <= LastNetworkError) => (
				AppUpdateError.StoreUnavailable,
				"The Microsoft Store can't be reached over the network."),

			ErrorServerExecutionFailed or ErrorServerStopping or ErrorServiceDisabled or ErrorRpcServerUnavailable or ErrorRpcCallFailed => (
				AppUpdateError.StoreUnavailable,
				"The Microsoft Store doesn't answer on this device."),

			_ => (
				AppUpdateError.Unknown,
				"The Microsoft Store reported an error."),
		};

		return new AppUpdateException(error, $"{text} (Microsoft Store error code 0x{errorCode:X8})", cause);
	}

	public static AppUpdateException CreateNotDownloadedException() =>
		new(AppUpdateError.UpdateNotDownloaded, $"The app hasn't downloaded an update since it started. Call {nameof(IAppUpdater.DownloadUpdateAsync)} first.");

	private static AppUpdateException CreateStateException(AppUpdateError error, string text, MicrosoftStoreUpdateState state) =>
		new(error, $"{text} (Microsoft Store state {state})");
}

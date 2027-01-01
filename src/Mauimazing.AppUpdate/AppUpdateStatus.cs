namespace Mauimazing.AppUpdate;

/// <summary>
/// What the app store answered when the app asked for an update.
/// </summary>
public enum AppUpdateStatus
{
	/// <summary>
	/// The store has no newer version of the app for this device.
	/// </summary>
	/// <remarks>
	/// On Android, Google Play can give this answer without a network connection too. On iOS and Mac Catalyst, the App
	/// Store can have a newer version that needs a newer operating system than the device has.
	/// </remarks>
	UpToDate = 0,

	/// <summary>
	/// The store has a newer version of the app.
	/// </summary>
	Available = 1,

	/// <summary>
	/// The app has started an update that isn't finished. Only Google Play gives this answer.
	/// </summary>
	/// <remarks>
	/// When the user left the screen of an immediate update halfway,
	/// <see cref="IAppUpdater.StartUpdateAsync(CancellationToken)"/> resumes the update. When a flexible update is
	/// downloading, <see cref="IAppUpdater.DownloadUpdateAsync(IProgress{double}, CancellationToken)"/> joins the
	/// download. The store doesn't tell the two apart, so call the method that your app started the update with.
	/// </remarks>
	InProgress = 2,

	/// <summary>
	/// The store has downloaded an update that isn't installed.
	/// <see cref="IAppUpdater.InstallUpdateAsync(CancellationToken)"/> installs it. Only Google Play gives this answer.
	/// </summary>
	/// <remarks>
	/// On Windows, a downloaded update stays <see cref="Available"/> until it is installed.
	/// </remarks>
	Downloaded = 3,
}

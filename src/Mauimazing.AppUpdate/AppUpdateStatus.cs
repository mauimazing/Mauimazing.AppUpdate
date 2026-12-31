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
	/// On Android, Google Play can give this answer without a network connection too.
	/// </remarks>
	UpToDate = 0,

	/// <summary>
	/// The store has a newer version of the app.
	/// </summary>
	Available = 1,

	/// <summary>
	/// The app has started an update that isn't finished, for example because the user left the screen of Google Play
	/// halfway. <see cref="IAppUpdater.StartUpdateAsync(CancellationToken)"/> resumes it.
	/// </summary>
	InProgress = 2,

	/// <summary>
	/// The store has downloaded an update that isn't installed.
	/// </summary>
	Downloaded = 3,
}

namespace Mauimazing.AppUpdate;

/// <summary>
/// The answer of the app store to
/// <see cref="IAppUpdater.CheckForUpdateAsync(CancellationToken)"/>.
/// </summary>
/// <remarks>
/// <para>
/// The answer describes the moment of the check. The methods of <see cref="IAppUpdater"/> that update the app ask the
/// store again by themselves, so you never pass an answer back to the plugin.
/// </para>
/// <para>
/// Your app can create an instance for its own tests, for example to return it from a fake <see cref="IAppUpdater"/>.
/// </para>
/// </remarks>
public sealed class AppUpdateInfo
{
	/// <summary>
	/// Gets whether the store has an update, and how far it has come.
	/// </summary>
	public required AppUpdateStatus Status { get; init; }

	/// <summary>
	/// Gets the version of the update, such as <c>2.1.0</c>, or <see langword="null"/> when the store doesn't tell it.
	/// </summary>
	/// <remarks>
	/// Always <see langword="null"/> on Android, where Google Play tells the build alone. The value corresponds to
	/// <c>AppInfo.Current.VersionString</c> of .NET MAUI.
	/// </remarks>
	public string? AvailableVersion { get; init; }

	/// <summary>
	/// Gets the build of the update, or <see langword="null"/> when the store doesn't tell it.
	/// </summary>
	/// <remarks>
	/// On Android, the version code of the update. The value corresponds to <c>AppInfo.Current.BuildString</c> of
	/// .NET MAUI.
	/// </remarks>
	public string? AvailableBuild { get; init; }

	/// <summary>
	/// Gets for how many days the update has been available, or <see langword="null"/> when the store doesn't tell it.
	/// </summary>
	/// <remarks>
	/// On Android, the days since the Play Store on this device learned about the update.
	/// </remarks>
	public int? DaysAvailable { get; init; }

	/// <summary>
	/// Gets the priority that you gave the update in the store, or <see langword="null"/> when the store doesn't tell
	/// it.
	/// </summary>
	/// <remarks>
	/// On Android, a value from 0, the default, to 5, the highest priority. You set it through the Google Play Developer
	/// API when you roll out the release. Google Play tells it only while <see cref="Status"/> is
	/// <see cref="AppUpdateStatus.Available"/>.
	/// </remarks>
	public int? Priority { get; init; }

	/// <summary>
	/// Gets a value indicating whether you marked the update as mandatory in the store.
	/// </summary>
	/// <remarks>
	/// Always <see langword="false"/> on Android, because Google Play has no such mark. The store doesn't enforce a
	/// mandatory update, so your app decides what happens to an old version.
	/// </remarks>
	public bool IsMandatory { get; init; }

	/// <summary>
	/// Gets a value indicating whether <see cref="IAppUpdater.StartUpdateAsync(CancellationToken)"/> can start or resume
	/// the update right now.
	/// </summary>
	/// <remarks>
	/// On Android, Google Play decides whether it allows an immediate update, during which it covers the app until the
	/// new version is installed.
	/// </remarks>
	public bool IsImmediateAllowed { get; init; }

	/// <summary>
	/// Gets a value indicating whether
	/// <see cref="IAppUpdater.DownloadUpdateAsync(IProgress{double}, CancellationToken)"/> can start a flexible update
	/// right now, which downloads while the user keeps using the app.
	/// </summary>
	/// <remarks>
	/// The value is about a new download. For an update that is already downloading or downloaded, look at
	/// <see cref="Status"/>.
	/// </remarks>
	public bool IsFlexibleAllowed { get; init; }
}

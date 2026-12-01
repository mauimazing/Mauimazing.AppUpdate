namespace Mauimazing.AppUpdate;

/// <summary>
/// Asks the app store of the platform for a newer version of the app and updates the app to it.
/// </summary>
/// <remarks>
/// Use <see cref="AppUpdater.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingAppUpdate(MauiAppBuilder)"/> and inject
/// <see cref="IAppUpdater"/>.
/// </remarks>
public interface IAppUpdater
{
	/// <summary>
	/// Gets a value indicating whether the current platform has an app store that this API can ask for updates.
	/// </summary>
	/// <remarks>
	/// Always <see langword="true"/> on Android, iOS, Mac Catalyst and Windows, where Google Play, the App Store
	/// and the Microsoft Store deliver updates. Always <see langword="false"/> on every other platform.
	/// </remarks>
	bool IsSupported { get; }
}

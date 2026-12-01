namespace Mauimazing.AppUpdate;

/// <summary>
/// Provides static access to the <see cref="IAppUpdater"/> implementation for the current platform.
/// </summary>
public static class AppUpdater
{
	private static IAppUpdater? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IAppUpdater"/> implementation for the current platform.
	/// </summary>
	public static IAppUpdater Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new AppUpdaterImplementation());

	internal static void SetDefault(IAppUpdater? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}

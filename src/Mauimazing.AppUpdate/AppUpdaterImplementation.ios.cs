namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation
{
	private const bool IsMac = false;

	private static string GetOSVersion() => UIDevice.CurrentDevice.SystemVersion;
}

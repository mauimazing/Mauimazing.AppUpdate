using System.Globalization;

namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation
{
	private const bool IsMac = true;

	private static string GetOSVersion()
	{
		var version = NSProcessInfo.ProcessInfo.OperatingSystemVersion;

		return string.Create(CultureInfo.InvariantCulture, $"{version.Major}.{version.Minor}.{version.PatchVersion}");
	}
}

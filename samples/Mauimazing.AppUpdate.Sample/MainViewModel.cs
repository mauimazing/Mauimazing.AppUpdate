namespace Mauimazing.AppUpdate.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IAppUpdater appUpdater)
	{
		ArgumentNullException.ThrowIfNull(appUpdater);

		var device = DeviceInfo.Current;

		IsSupported = appUpdater.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Store updates are supported" : "Store updates aren't supported";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(AppUpdater.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(appUpdater, AppUpdater.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
	}

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return "Google Play delivers the updates of an Android app.";
		}

		if (platform == DevicePlatform.iOS)
		{
			return "The App Store delivers the updates of an iOS app.";
		}

		if (platform == DevicePlatform.MacCatalyst)
		{
			return "The App Store delivers the updates of a Mac app.";
		}

		if (platform == DevicePlatform.WinUI)
		{
			return "The Microsoft Store delivers the updates of a Windows app.";
		}

		return isSupported
			? "This platform has an app store that the plugin can ask for updates."
			: "The plugin has no app store for this platform.";
	}
}

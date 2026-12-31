using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Mauimazing.AppUpdate.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private readonly IAppUpdater _appUpdater;

	private AppUpdateInfo? _update;

	private IReadOnlyList<ResultRow> _checkRows = [];

	private bool _isChecking;

	private bool _isUpdating;

	private string _checkStatus;

	private string _updateStatus = "Check for an update first.";

	private string _startText = "Start the update";

	public MainViewModel(IAppUpdater appUpdater)
	{
		ArgumentNullException.ThrowIfNull(appUpdater);

		_appUpdater = appUpdater;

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

		_checkStatus = IsSupported ? "Tap the button to ask the store." : "No update can arrive on this device.";

		CheckCommand = new Command(
			async () => await CheckAsync(),
			() => IsSupported && !IsChecking);

		StartCommand = new Command(
			async () => await StartAsync(),
			() => !IsUpdating && _update is { IsImmediateAllowed: true });
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command CheckCommand { get; }

	public Command StartCommand { get; }

	public IReadOnlyList<ResultRow> CheckRows
	{
		get => _checkRows;
		private set => SetProperty(ref _checkRows, value);
	}

	public bool IsChecking
	{
		get => _isChecking;
		private set
		{
			if (SetProperty(ref _isChecking, value))
			{
				CheckCommand.ChangeCanExecute();
			}
		}
	}

	public bool IsUpdating
	{
		get => _isUpdating;
		private set
		{
			if (SetProperty(ref _isUpdating, value))
			{
				StartCommand.ChangeCanExecute();
			}
		}
	}

	public string CheckStatus
	{
		get => _checkStatus;
		private set => SetProperty(ref _checkStatus, value);
	}

	public string UpdateStatus
	{
		get => _updateStatus;
		private set => SetProperty(ref _updateStatus, value);
	}

	public string StartText
	{
		get => _startText;
		private set => SetProperty(ref _startText, value);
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

	private static string FormatError(Exception exception) =>
		exception is AppUpdateException { Error: var error }
			? $"✕ {nameof(AppUpdateException)}, {error}: {exception.Message}"
			: $"✕ {exception.GetType().Name}: {exception.Message}";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return isSupported
				? "The Play Store is on this device, so Google Play can update the app."
				: "The Play Store is missing or turned off, so no update can arrive.";
		}

		return "The plugin updates apps on Android only.";
	}

	private static List<ResultRow> CreateRows(AppUpdateInfo update) =>
	[
		new(nameof(AppUpdateInfo.Status), update.Status.ToString()),
		new(nameof(AppUpdateInfo.AvailableVersion), update.AvailableVersion ?? "null"),
		new(nameof(AppUpdateInfo.AvailableBuild), update.AvailableBuild ?? "null"),
		new(nameof(AppUpdateInfo.DaysAvailable), FormatNumber(update.DaysAvailable)),
		new(nameof(AppUpdateInfo.Priority), FormatNumber(update.Priority)),
		new(nameof(AppUpdateInfo.IsMandatory), FormatBool(update.IsMandatory)),
		new(nameof(AppUpdateInfo.IsImmediateAllowed), FormatBool(update.IsImmediateAllowed)),
		new(nameof(AppUpdateInfo.IsFlexibleAllowed), FormatBool(update.IsFlexibleAllowed)),
	];

	private static string FormatNumber(int? value) => value?.ToString(CultureInfo.CurrentCulture) ?? "null";

	private async Task CheckAsync()
	{
		IsChecking = true;
		CheckStatus = "Asking the store…";

		try
		{
			SetUpdate(await _appUpdater.CheckForUpdateAsync());
			CheckStatus = "✓ The store answered.";
		}
		catch (Exception exception)
		{
			SetUpdate(null);
			CheckStatus = FormatError(exception);
		}
		finally
		{
			IsChecking = false;
		}
	}

	private async Task StartAsync()
	{
		IsUpdating = true;
		UpdateStatus = "The store runs the update…";

		try
		{
			await _appUpdater.StartUpdateAsync();
			UpdateStatus = "✓ The store reported that the update went through.";
		}
		catch (OperationCanceledException)
		{
			UpdateStatus = "Canceled: you declined the update.";
		}
		catch (Exception exception)
		{
			UpdateStatus = FormatError(exception);
		}
		finally
		{
			IsUpdating = false;
		}
	}

	private void SetUpdate(AppUpdateInfo? update)
	{
		_update = update;

		CheckRows = update is null ? [] : CreateRows(update);
		StartText = update?.Status == AppUpdateStatus.InProgress ? "Resume the update" : "Start the update";
		UpdateStatus = update switch
		{
			null => "Check for an update first.",
			{ Status: AppUpdateStatus.UpToDate } => "There is no update to start.",
			{ IsImmediateAllowed: false } => "The store doesn't allow an immediate update right now.",
			{ Status: AppUpdateStatus.InProgress } => "The update isn't finished. The store covers the app while it runs.",
			_ => "The store covers the app while it runs the update.",
		};

		StartCommand.ChangeCanExecute();
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

		return true;
	}
}

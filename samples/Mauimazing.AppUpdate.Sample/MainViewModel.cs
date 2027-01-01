using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Mauimazing.AppUpdate.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private readonly IAppUpdater _appUpdater;

	private readonly bool _isAppStore;

	private readonly bool _isMicrosoftStore;

	private AppUpdateInfo? _update;

	private IReadOnlyList<ResultRow> _checkRows = [];

	private bool _isChecking;

	private bool _isUpdating;

	private bool _isFlexibleUpdateRunning;

	private bool _isDownloaded;

	private double _downloadProgress;

	private string _checkStatus;

	private string _updateStatus = "Check for an update first.";

	private string _startText = "Start the update";

	private string _downloadStatus = "Check for an update first.";

	private string _downloadText = "Download the update";

	public MainViewModel(IAppUpdater appUpdater)
	{
		ArgumentNullException.ThrowIfNull(appUpdater);

		_appUpdater = appUpdater;

		var device = DeviceInfo.Current;

		_isAppStore = device.Platform == DevicePlatform.iOS || device.Platform == DevicePlatform.MacCatalyst;
		_isMicrosoftStore = device.Platform == DevicePlatform.WinUI;

		IsSupported = appUpdater.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Store updates are supported" : "Store updates aren't supported";
		StatusDetail = GetStatusDetail(device.Platform);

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
			() => !IsBusy && _update is { IsImmediateAllowed: true });

		DownloadCommand = new Command(
			async () => await DownloadAsync(),
			() => !IsBusy
				&& !_isDownloaded
				&& _update is { Status: AppUpdateStatus.InProgress } or { Status: AppUpdateStatus.Available, IsFlexibleAllowed: true });

		InstallCommand = new Command(
			async () => await InstallAsync(),
			() => !IsBusy && _isDownloaded);
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command CheckCommand { get; }

	public Command StartCommand { get; }

	public Command DownloadCommand { get; }

	public Command InstallCommand { get; }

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
				ChangeCanUpdate();
			}
		}
	}

	public bool IsFlexibleUpdateRunning
	{
		get => _isFlexibleUpdateRunning;
		private set
		{
			if (SetProperty(ref _isFlexibleUpdateRunning, value))
			{
				ChangeCanUpdate();
			}
		}
	}

	public double DownloadProgress
	{
		get => _downloadProgress;
		private set => SetProperty(ref _downloadProgress, value);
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

	public string DownloadStatus
	{
		get => _downloadStatus;
		private set => SetProperty(ref _downloadStatus, value);
	}

	public string DownloadText
	{
		get => _downloadText;
		private set => SetProperty(ref _downloadText, value);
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

	private bool IsBusy => IsUpdating || IsFlexibleUpdateRunning;

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string FormatError(Exception exception) =>
		exception is AppUpdateException { Error: var error }
			? $"✕ {nameof(AppUpdateException)}, {error}: {exception.Message}"
			: $"✕ {exception.GetType().Name}: {exception.Message}";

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

	private string GetStatusDetail(DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return IsSupported
				? "The Play Store is on this device, so Google Play can update the app."
				: "The Play Store is missing or turned off, so no update can arrive.";
		}

		if (_isMicrosoftStore)
		{
			return IsSupported
				? "The app runs as a package, so the Microsoft Store can update it."
				: "The app runs without a package, so no update can arrive from the Microsoft Store.";
		}

		return "The App Store tells the app about a newer version, and you install it on the page of the app there.";
	}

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
		UpdateStatus = _isAppStore ? "Opening the App Store…" : "The store runs the update…";

		try
		{
			await _appUpdater.StartUpdateAsync();
			UpdateStatus = _isAppStore
				? "✓ The App Store has opened. Tap Update there."
				: "✓ The store reported that the update went through.";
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

	private async Task DownloadAsync()
	{
		IsFlexibleUpdateRunning = true;
		DownloadProgress = 0;
		DownloadStatus = "Waiting for the store…";

		try
		{
			await _appUpdater.DownloadUpdateAsync(new Progress<double>(ShowProgress));

			_isDownloaded = true;
			DownloadProgress = 1;
			DownloadStatus = "✓ The update is downloaded and ready to install.";
		}
		catch (OperationCanceledException)
		{
			DownloadStatus = "Canceled: you declined the update or canceled its download.";
		}
		catch (Exception exception)
		{
			DownloadStatus = FormatError(exception);
		}
		finally
		{
			IsFlexibleUpdateRunning = false;
		}
	}

	private async Task InstallAsync()
	{
		IsFlexibleUpdateRunning = true;
		DownloadStatus = "The store installs the update…";

		try
		{
			await _appUpdater.InstallUpdateAsync();
			_isDownloaded = !_isMicrosoftStore;
			DownloadStatus = _isMicrosoftStore
				? "✓ The store has installed the update."
				: "✓ The store has taken over the installation.";
		}
		catch (OperationCanceledException)
		{
			DownloadStatus = "Canceled: you declined the installation.";
		}
		catch (Exception exception)
		{
			DownloadStatus = FormatError(exception);
		}
		finally
		{
			IsFlexibleUpdateRunning = false;
		}
	}

	private void ShowProgress(double progress)
	{
		if (!IsFlexibleUpdateRunning)
		{
			return;
		}

		DownloadProgress = progress;
		DownloadStatus = $"Downloading… {progress.ToString("P0", CultureInfo.CurrentCulture)}";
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
			_ when _isAppStore => "The page of the app opens in the App Store, where you tap Update.",
			_ when _isMicrosoftStore => "Windows asks you before the download and before the installation.",
			_ => "The store covers the app while it runs the update.",
		};

		SetDownload(update);
		ChangeCanUpdate();
	}

	private void SetDownload(AppUpdateInfo? update)
	{
		var isDownloadRemembered = _isMicrosoftStore && _isDownloaded;

		if (IsFlexibleUpdateRunning || isDownloadRemembered)
		{
			return;
		}

		_isDownloaded = update?.Status == AppUpdateStatus.Downloaded;

		DownloadProgress = _isDownloaded ? 1 : 0;
		DownloadText = update?.Status == AppUpdateStatus.InProgress ? "Join the download" : "Download the update";
		DownloadStatus = update switch
		{
			null => "Check for an update first.",
			{ Status: AppUpdateStatus.UpToDate } => "There is no update to download.",
			{ Status: AppUpdateStatus.Downloaded } => "The update is downloaded and ready to install.",
			{ Status: AppUpdateStatus.InProgress } => "The update isn't finished. If you started it with the download button, the button joins its download.",
			_ when _isAppStore => "The App Store has no flexible update.",
			{ IsFlexibleAllowed: false } => "The store doesn't allow a flexible update right now.",
			_ => "The store downloads the update while you keep using the app.",
		};
	}

	private void ChangeCanUpdate()
	{
		StartCommand.ChangeCanExecute();
		DownloadCommand.ChangeCanExecute();
		InstallCommand.ChangeCanExecute();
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

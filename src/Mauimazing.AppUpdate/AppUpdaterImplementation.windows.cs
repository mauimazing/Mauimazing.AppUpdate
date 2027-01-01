using Windows.Foundation;
using Windows.Services.Store;
using WinRT.Interop;
using Package = Windows.ApplicationModel.Package;
using PackageSignatureKind = Windows.ApplicationModel.PackageSignatureKind;

namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation
{
	private static IReadOnlyList<StorePackageUpdate>? _downloadedUpdates;

	public bool IsSupported => AppInfo.Current.PackagingModel == AppPackagingModel.Packaged;

	private static partial Task<AppUpdateInfo> CheckForUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		MainThread.InvokeOnMainThreadAsync(async () =>
		{
			var updates = await RequestUpdatesAsync(GetStoreContext(), cancellationToken);

			return CreateInfo(updates);
		});

	private static partial Task StartUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		MainThread.InvokeOnMainThreadAsync(async () =>
		{
			var context = GetStoreContext();
			var updates = await RequestUpdatesAsync(context, cancellationToken);

			MicrosoftStoreUpdate.ThrowIfUpToDate(CreateInfo(updates));

			await InstallAsync(context, updates, cancellationToken);
		});

	private static partial Task DownloadUpdateOnPlatformAsync(IProgress<double>? progress, CancellationToken cancellationToken) =>
		MainThread.InvokeOnMainThreadAsync(async () =>
		{
			var context = GetStoreContext();
			var updates = await RequestUpdatesAsync(context, cancellationToken);

			MicrosoftStoreUpdate.ThrowIfUpToDate(CreateInfo(updates));

			await RunUpdateAsync(() => context.RequestDownloadStorePackageUpdatesAsync(updates), progress, cancellationToken);

			_downloadedUpdates = updates;
			progress?.Report(1);
		});

	private static partial Task InstallUpdateOnPlatformAsync(CancellationToken cancellationToken) =>
		MainThread.InvokeOnMainThreadAsync(async () =>
		{
			var updates = _downloadedUpdates ?? throw MicrosoftStoreUpdate.CreateNotDownloadedException();

			await InstallAsync(GetStoreContext(), updates, cancellationToken);
		});

	private static async Task InstallAsync(StoreContext context, IReadOnlyList<StorePackageUpdate> updates, CancellationToken cancellationToken)
	{
		await RunUpdateAsync(() => context.RequestDownloadAndInstallStorePackageUpdatesAsync(updates), progress: null, cancellationToken);

		_downloadedUpdates = null;
	}

	private static StoreContext GetStoreContext()
	{
		var window = WindowStateManager.Default.GetActiveWindow()
			?? throw new InvalidOperationException("The app has no window that the dialogs of the Microsoft Store can belong to.");

		try
		{
			var context = StoreContext.GetDefault();
			InitializeWithWindow.Initialize(context, WindowNative.GetWindowHandle(window));

			return context;
		}
		catch (Exception exception)
		{
			throw MicrosoftStoreUpdate.CreateException(exception);
		}
	}

	private static Task<IReadOnlyList<StorePackageUpdate>> RequestUpdatesAsync(StoreContext context, CancellationToken cancellationToken) =>
		AskStoreAsync(() => context.GetAppAndOptionalStorePackageUpdatesAsync().AsTask(cancellationToken), cancellationToken);

	private static async Task RunUpdateAsync(
		Func<IAsyncOperationWithProgress<StorePackageUpdateResult, StorePackageUpdateStatus>> start,
		IProgress<double>? progress,
		CancellationToken cancellationToken)
	{
		var result = await AskStoreAsync(
			() =>
			{
				var operation = start();

				if (progress is not null)
				{
					operation.Progress = (_, status) =>
					{
						if (!cancellationToken.IsCancellationRequested)
						{
							progress.Report(DownloadProgress.FromShare(status.TotalDownloadProgress));
						}
					};
				}

				return operation.AsTask(cancellationToken);
			},
			cancellationToken);

		MicrosoftStoreUpdate.ThrowIfNotCompleted((MicrosoftStoreUpdateState)result.OverallState);
	}

	private static async Task<T> AskStoreAsync<T>(Func<Task<T>> request, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		try
		{
			return await request().WaitAsync(cancellationToken);
		}
		catch (Exception exception) when (exception is not OperationCanceledException)
		{
			throw MicrosoftStoreUpdate.CreateException(exception);
		}
	}

	private static AppUpdateInfo CreateInfo(IReadOnlyList<StorePackageUpdate> updates) =>
		MicrosoftStoreUpdate.CreateInfo(
			mandatoryFlags: [.. updates.Select(update => update.Mandatory)],
			isSignedByStore: Package.Current.SignatureKind == PackageSignatureKind.Store);
}

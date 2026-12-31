namespace Mauimazing.AppUpdate;

internal sealed partial class AppUpdaterImplementation : IAppUpdater
{
	private readonly SingleOperation _operation = new();

	public Task<AppUpdateInfo> CheckForUpdateAsync(CancellationToken cancellationToken = default) =>
		GetRejection<AppUpdateInfo>(cancellationToken) ?? CheckForUpdateCoreAsync(cancellationToken);

	public Task StartUpdateAsync(CancellationToken cancellationToken = default) =>
		RunOperationAsync(() => StartUpdateOnPlatformAsync(cancellationToken), cancellationToken);

	public Task DownloadUpdateAsync(IProgress<double>? progress = null, CancellationToken cancellationToken = default) =>
		RunOperationAsync(() => DownloadUpdateOnPlatformAsync(progress, cancellationToken), cancellationToken);

	public Task InstallUpdateAsync(CancellationToken cancellationToken = default) =>
		RunOperationAsync(() => InstallUpdateOnPlatformAsync(cancellationToken), cancellationToken);

	private static partial Task<AppUpdateInfo> CheckForUpdateOnPlatformAsync(CancellationToken cancellationToken);

	private static partial Task StartUpdateOnPlatformAsync(CancellationToken cancellationToken);

	private static partial Task DownloadUpdateOnPlatformAsync(IProgress<double>? progress, CancellationToken cancellationToken);

	private static partial Task InstallUpdateOnPlatformAsync(CancellationToken cancellationToken);

	private static async Task<AppUpdateInfo> CheckForUpdateCoreAsync(CancellationToken cancellationToken)
	{
		try
		{
			return await CheckForUpdateOnPlatformAsync(cancellationToken).ConfigureAwait(false);
		}
		catch (Exception exception) when (IsUnexpected(exception))
		{
			throw CreateUnexpectedFailure(exception);
		}
	}

	private static async Task RunOperationCoreAsync(Func<Task> operation)
	{
		try
		{
			await operation().ConfigureAwait(false);
		}
		catch (Exception exception) when (IsUnexpected(exception))
		{
			throw CreateUnexpectedFailure(exception);
		}
	}

	private static bool IsUnexpected(Exception exception) =>
		exception is ObjectDisposedException
		|| exception is not (AppUpdateException or FeatureNotSupportedException or InvalidOperationException or OperationCanceledException);

	private static AppUpdateException CreateUnexpectedFailure(Exception cause) =>
		new(AppUpdateError.Unknown, $"The app store failed unexpectedly. ({cause.GetType().Name}: {cause.Message})", cause);

	private Task RunOperationAsync(Func<Task> operation, CancellationToken cancellationToken) =>
		GetRejection<bool>(cancellationToken) ?? _operation.RunAsync(() => RunOperationCoreAsync(operation));

	private Task<T>? GetRejection<T>(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<T>(cancellationToken);
		}

		return IsSupported
			? null
			: Task.FromException<T>(new FeatureNotSupportedException(
				$"No update can arrive through an app store on this device. Check {nameof(IAppUpdater)}.{nameof(IsSupported)} first."));
	}
}

namespace Mauimazing.AppUpdate;

internal sealed class GooglePlayDownload(IProgress<double>? progress)
{
	private TaskCompletionSource<(GooglePlayInstallStatus InstallStatus, int ErrorCode)> _end = CreateEnd();

	public bool TryJoin(GooglePlayInstallStatus installStatus, long bytesDownloaded, long totalBytes)
	{
		if (installStatus is not (GooglePlayInstallStatus.Pending or GooglePlayInstallStatus.Downloading)
			&& !GooglePlayUpdate.IsReadyToInstall(installStatus))
		{
			return false;
		}

		Update(installStatus, bytesDownloaded, totalBytes, errorCode: 0);

		return true;
	}

	public void Restart() => _end = CreateEnd();

	public void Update(GooglePlayInstallStatus installStatus, long bytesDownloaded, long totalBytes, int errorCode)
	{
		if (_end.Task.IsCompleted)
		{
			return;
		}

		switch (installStatus)
		{
			case GooglePlayInstallStatus.Downloaded or GooglePlayInstallStatus.Installing or GooglePlayInstallStatus.Installed:
				progress?.Report(1);
				_end.TrySetResult((installStatus, errorCode));
				break;

			case GooglePlayInstallStatus.Failed or GooglePlayInstallStatus.Canceled:
				_end.TrySetResult((installStatus, errorCode));
				break;

			default:
				if (DownloadProgress.FromBytes(bytesDownloaded, totalBytes) is { } share)
				{
					progress?.Report(share);
				}

				break;
		}
	}

	public async Task WaitForEndAsync(CancellationToken cancellationToken)
	{
		var (installStatus, errorCode) = await _end.Task.WaitAsync(cancellationToken).ConfigureAwait(false);

		switch (installStatus)
		{
			case GooglePlayInstallStatus.Failed:
				throw GooglePlayUpdate.CreateException(errorCode, cause: null);

			case GooglePlayInstallStatus.Canceled:
				throw new OperationCanceledException("The download of the update was canceled.");
		}
	}

	private static TaskCompletionSource<(GooglePlayInstallStatus InstallStatus, int ErrorCode)> CreateEnd() =>
		new(TaskCreationOptions.RunContinuationsAsynchronously);
}

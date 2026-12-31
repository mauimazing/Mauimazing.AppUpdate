namespace Mauimazing.AppUpdate.Tests;

public sealed class GooglePlayDownloadTests
{
	private readonly RecordedProgress _progress = new();

	private readonly GooglePlayDownload _download;

	public GooglePlayDownloadTests() => _download = new GooglePlayDownload(_progress);

	[Theory]
	[InlineData(0)]
	[InlineData(4)]
	[InlineData(5)]
	[InlineData(6)]
	public async Task TryJoin_NoDownloadRuns_ReturnsFalseAndKeepsWaiting(int installStatus)
	{
		Assert.False(_download.TryJoin((GooglePlayInstallStatus)installStatus, bytesDownloaded: 100, totalBytes: 400));

		await AssertStillWaitsAsync();
		Assert.Empty(_progress.Values);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	public async Task TryJoin_DownloadRuns_ReportsItsProgressAndKeepsWaiting(int installStatus)
	{
		Assert.True(_download.TryJoin((GooglePlayInstallStatus)installStatus, bytesDownloaded: 100, totalBytes: 400));

		await AssertStillWaitsAsync();
		Assert.Equal([0.25], _progress.Values);
	}

	[Theory]
	[InlineData(3)]
	[InlineData(11)]
	public async Task TryJoin_AlreadyDownloaded_EndsAtOnce(int installStatus)
	{
		Assert.True(_download.TryJoin((GooglePlayInstallStatus)installStatus, bytesDownloaded: 0, totalBytes: 0));

		await _download.WaitForEndAsync(TestContext.Current.CancellationToken);
		Assert.Equal([1], _progress.Values);
	}

	[Theory]
	[InlineData(3)]
	[InlineData(4)]
	[InlineData(11)]
	public async Task Update_UntilDownloaded_ReportsEveryShareAndEnds(int installStatus)
	{
		_download.Update(GooglePlayInstallStatus.Pending, bytesDownloaded: 0, totalBytes: 0, errorCode: 0);
		_download.Update(GooglePlayInstallStatus.Downloading, bytesDownloaded: 0, totalBytes: 400, errorCode: 0);
		_download.Update(GooglePlayInstallStatus.Downloading, bytesDownloaded: 300, totalBytes: 400, errorCode: 0);
		await AssertStillWaitsAsync();

		_download.Update((GooglePlayInstallStatus)installStatus, bytesDownloaded: 0, totalBytes: 0, errorCode: 0);

		await _download.WaitForEndAsync(TestContext.Current.CancellationToken);
		Assert.Equal([0, 0.75, 1], _progress.Values);
	}

	[Theory]
	[InlineData(-100, AppUpdateError.Unknown)]
	[InlineData(0, AppUpdateError.Unknown)]
	[InlineData(-6, AppUpdateError.UpdateNotAllowed)]
	public async Task Update_Failed_EndsWithTheErrorOfTheCode(int errorCode, AppUpdateError error)
	{
		_download.Update(GooglePlayInstallStatus.Failed, bytesDownloaded: 100, totalBytes: 400, errorCode);

		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => _download.WaitForEndAsync(TestContext.Current.CancellationToken));

		Assert.Equal(error, exception.Error);
		Assert.EndsWith($"(Google Play error code {errorCode})", exception.Message, StringComparison.Ordinal);
		Assert.Empty(_progress.Values);
	}

	[Fact]
	public async Task Update_Canceled_EndsAsCancellation()
	{
		_download.Update(GooglePlayInstallStatus.Canceled, bytesDownloaded: 100, totalBytes: 400, errorCode: 0);

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _download.WaitForEndAsync(TestContext.Current.CancellationToken));
		Assert.Empty(_progress.Values);
	}

	[Fact]
	public async Task Update_AfterTheEnd_ChangesNothing()
	{
		_download.Update(GooglePlayInstallStatus.Downloaded, bytesDownloaded: 0, totalBytes: 0, errorCode: 0);

		_download.Update(GooglePlayInstallStatus.Downloading, bytesDownloaded: 100, totalBytes: 400, errorCode: 0);
		_download.Update(GooglePlayInstallStatus.Failed, bytesDownloaded: 0, totalBytes: 0, errorCode: -100);

		await _download.WaitForEndAsync(TestContext.Current.CancellationToken);
		Assert.Equal([1], _progress.Values);
	}

	[Fact]
	public async Task Restart_AfterAnEarlierDownloadFailed_WaitsForTheNextOne()
	{
		_download.Update(GooglePlayInstallStatus.Failed, bytesDownloaded: 0, totalBytes: 0, errorCode: -100);

		_download.Restart();

		await AssertStillWaitsAsync();
		_download.Update(GooglePlayInstallStatus.Downloaded, bytesDownloaded: 0, totalBytes: 0, errorCode: 0);
		await _download.WaitForEndAsync(TestContext.Current.CancellationToken);
	}

	[Fact]
	public async Task WaitForEndAsync_CanceledToken_StopsWaiting()
	{
		using var source = new CancellationTokenSource();
		var wait = _download.WaitForEndAsync(source.Token);

		await source.CancelAsync();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
	}

	[Fact]
	public async Task Update_WithoutProgress_StillEnds()
	{
		var download = new GooglePlayDownload(progress: null);

		download.Update(GooglePlayInstallStatus.Downloading, bytesDownloaded: 100, totalBytes: 400, errorCode: 0);
		download.Update(GooglePlayInstallStatus.Downloaded, bytesDownloaded: 0, totalBytes: 0, errorCode: 0);

		await download.WaitForEndAsync(TestContext.Current.CancellationToken);
	}

	private async Task AssertStillWaitsAsync()
	{
		using var source = new CancellationTokenSource();
		var wait = _download.WaitForEndAsync(source.Token);

		Assert.False(wait.IsCompleted);

		await source.CancelAsync();
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
	}

	private sealed class RecordedProgress : IProgress<double>
	{
		public List<double> Values { get; } = [];

		public void Report(double value) => Values.Add(value);
	}
}

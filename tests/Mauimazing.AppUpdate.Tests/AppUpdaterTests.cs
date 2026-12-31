namespace Mauimazing.AppUpdate.Tests;

public sealed class AppUpdaterTests : IDisposable
{
	public void Dispose() => AppUpdater.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = AppUpdater.Default;
		var second = AppUpdater.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(AppUpdater.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeAppUpdater();

		AppUpdater.SetDefault(fake);

		Assert.Same(fake, AppUpdater.Default);
	}

	[Fact]
	public void UseMauimazingAppUpdate_RegistersDefaultAsSingleton()
	{
		var fake = new FakeAppUpdater();
		AppUpdater.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingAppUpdate();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IAppUpdater>());
	}

	[Fact]
	public async Task CheckForUpdateAsync_CanceledToken_ReturnsCanceledTask()
	{
		var task = AppUpdater.Default.CheckForUpdateAsync(new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task CheckForUpdateAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppUpdater.Default.CheckForUpdateAsync(TestContext.Current.CancellationToken));

	[Fact]
	public async Task StartUpdateAsync_CanceledToken_ReturnsCanceledTask()
	{
		var task = AppUpdater.Default.StartUpdateAsync(new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task StartUpdateAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppUpdater.Default.StartUpdateAsync(TestContext.Current.CancellationToken));

	[Fact]
	public async Task DownloadUpdateAsync_CanceledToken_ReturnsCanceledTask()
	{
		var task = AppUpdater.Default.DownloadUpdateAsync(cancellationToken: new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task DownloadUpdateAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppUpdater.Default.DownloadUpdateAsync(cancellationToken: TestContext.Current.CancellationToken));

	[Fact]
	public async Task InstallUpdateAsync_CanceledToken_ReturnsCanceledTask()
	{
		var task = AppUpdater.Default.InstallUpdateAsync(new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task InstallUpdateAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppUpdater.Default.InstallUpdateAsync(TestContext.Current.CancellationToken));

	private sealed class FakeAppUpdater : IAppUpdater
	{
		public bool IsSupported => true;

		public Task<AppUpdateInfo> CheckForUpdateAsync(CancellationToken cancellationToken = default) =>
			Task.FromResult(new AppUpdateInfo { Status = AppUpdateStatus.UpToDate });

		public Task StartUpdateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

		public Task DownloadUpdateAsync(IProgress<double>? progress = null, CancellationToken cancellationToken = default) => Task.CompletedTask;

		public Task InstallUpdateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
	}
}

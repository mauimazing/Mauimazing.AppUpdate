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

	private sealed class FakeAppUpdater : IAppUpdater
	{
		public bool IsSupported => true;
	}
}

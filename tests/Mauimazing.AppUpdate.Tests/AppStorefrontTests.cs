namespace Mauimazing.AppUpdate.Tests;

public sealed class AppStorefrontTests
{
	[Fact]
	public async Task GetCodeAsync_StorefrontThatLoadsLater_WaitsForIt()
	{
		var codes = new Queue<string?>([null, null, "DEU"]);

		var code = await AppStorefront.GetCodeAsync(codes.Dequeue, TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);

		Assert.Equal("DEU", code);
	}

	[Fact]
	public async Task GetCodeAsync_NoStorefront_IsNullAfterTheTimeout() =>
		Assert.Null(await AppStorefront.GetCodeAsync(static () => null, TimeSpan.FromMilliseconds(60), TestContext.Current.CancellationToken));

	[Fact]
	public async Task GetCodeAsync_TokenCanceledWhileStoreKitHangs_StopsWaiting()
	{
		using var cancellation = new CancellationTokenSource();
		using var end = new ManualResetEventSlim();

		var task = AppStorefront.GetCodeAsync(
			() =>
			{
				cancellation.Cancel();
				end.Wait(TimeSpan.FromSeconds(30));

				return "DEU";
			},
			TimeSpan.FromSeconds(30),
			cancellation.Token);

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);

		end.Set();
	}
}

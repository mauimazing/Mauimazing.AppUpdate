namespace Mauimazing.AppUpdate.Tests;

public sealed class SingleOperationTests
{
	private readonly SingleOperation _operation = new();

	[Fact]
	public async Task RunAsync_WhileAnotherRuns_ThrowsAndLeavesTheFirstRunning()
	{
		var completion = new TaskCompletionSource();
		var first = _operation.RunAsync(() => completion.Task);
		var isSecondStarted = false;

		var second = _operation.RunAsync(() =>
		{
			isSecondStarted = true;

			return Task.CompletedTask;
		});

		await Assert.ThrowsAsync<InvalidOperationException>(() => second);
		Assert.False(isSecondStarted);
		Assert.False(first.IsCompleted);

		completion.SetResult();
		await first;
	}

	[Fact]
	public async Task RunAsync_AfterTheFirstCompleted_Runs()
	{
		await _operation.RunAsync(() => Task.CompletedTask);

		await _operation.RunAsync(() => Task.CompletedTask);
	}

	[Fact]
	public async Task RunAsync_AfterTheFirstFailed_Runs()
	{
		await Assert.ThrowsAsync<TimeoutException>(() => _operation.RunAsync(() => Task.FromException(new TimeoutException())));
		await Assert.ThrowsAsync<TimeoutException>(() => _operation.RunAsync(() => throw new TimeoutException()));

		await _operation.RunAsync(() => Task.CompletedTask);
	}

	[Fact]
	public async Task RunAsync_AfterTheFirstWasCanceled_Runs()
	{
		var canceled = new CancellationToken(canceled: true);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _operation.RunAsync(() => Task.FromCanceled(canceled)));

		await _operation.RunAsync(() => Task.CompletedTask);
	}
}

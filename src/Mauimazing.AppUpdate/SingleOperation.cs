namespace Mauimazing.AppUpdate;

internal sealed class SingleOperation
{
	private int _isRunning;

	public async Task RunAsync(Func<Task> operation)
	{
		if (Interlocked.Exchange(ref _isRunning, 1) == 1)
		{
			throw new InvalidOperationException("Another call that updates the app hasn't ended.");
		}

		try
		{
			await operation().ConfigureAwait(false);
		}
		finally
		{
			Volatile.Write(ref _isRunning, 0);
		}
	}
}

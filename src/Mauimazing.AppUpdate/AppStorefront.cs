using System.Diagnostics;

namespace Mauimazing.AppUpdate;

internal static class AppStorefront
{
	private static readonly TimeSpan _interval = TimeSpan.FromMilliseconds(50);

	public static Task<string?> GetCodeAsync(Func<string?> read, TimeSpan timeout, CancellationToken cancellationToken) =>
		Task.Run(() => WaitForCodeAsync(read, timeout, cancellationToken), cancellationToken).WaitAsync(cancellationToken);

	private static async Task<string?> WaitForCodeAsync(Func<string?> read, TimeSpan timeout, CancellationToken cancellationToken)
	{
		var start = Stopwatch.GetTimestamp();

		while (true)
		{
			if (read() is { } code)
			{
				return code;
			}

			if (Stopwatch.GetElapsedTime(start) >= timeout)
			{
				return null;
			}

			await Task.Delay(_interval, cancellationToken).ConfigureAwait(false);
		}
	}
}

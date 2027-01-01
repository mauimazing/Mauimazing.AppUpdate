using System.Globalization;

namespace Mauimazing.AppUpdate;

internal static class VersionComparison
{
	public static int Compare(string left, string right)
	{
		if (!TryParse(left, out var leftParts) || !TryParse(right, out var rightParts))
		{
			throw new AppUpdateException(
				AppUpdateError.Unknown,
				$"The versions \"{left}\" and \"{right}\" can't be compared. A version has to consist of numbers that are separated by periods.");
		}

		for (var index = 0; index < Math.Max(leftParts.Length, rightParts.Length); index++)
		{
			var result = GetPart(leftParts, index).CompareTo(GetPart(rightParts, index));

			if (result != 0)
			{
				return result;
			}
		}

		return 0;
	}

	private static long GetPart(long[] parts, int index) => index < parts.Length ? parts[index] : 0;

	private static bool TryParse(string version, out long[] parts)
	{
		var texts = version.Split('.');
		parts = new long[texts.Length];

		for (var index = 0; index < texts.Length; index++)
		{
			if (!long.TryParse(texts[index], NumberStyles.None, CultureInfo.InvariantCulture, out parts[index]))
			{
				return false;
			}
		}

		return true;
	}
}

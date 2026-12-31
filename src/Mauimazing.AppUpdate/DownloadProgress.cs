namespace Mauimazing.AppUpdate;

internal static class DownloadProgress
{
	public static double? FromBytes(long downloaded, long total) =>
		total > 0 ? Math.Clamp((double)downloaded / total, 0, 1) : null;
}

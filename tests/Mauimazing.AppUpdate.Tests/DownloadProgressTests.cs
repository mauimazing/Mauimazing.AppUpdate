namespace Mauimazing.AppUpdate.Tests;

public sealed class DownloadProgressTests
{
	[Theory]
	[InlineData(0, 400, 0)]
	[InlineData(100, 400, 0.25)]
	[InlineData(400, 400, 1)]
	[InlineData(3_000_000_000, 6_000_000_000, 0.5)]
	public void FromBytes_KnownTotal_IsTheDownloadedShare(long downloaded, long total, double expected) =>
		Assert.Equal(expected, DownloadProgress.FromBytes(downloaded, total));

	[Theory]
	[InlineData(0, 0)]
	[InlineData(100, 0)]
	[InlineData(100, -1)]
	public void FromBytes_UnknownTotal_HasNoValue(long downloaded, long total) =>
		Assert.Null(DownloadProgress.FromBytes(downloaded, total));

	[Theory]
	[InlineData(500, 400, 1)]
	[InlineData(-1, 400, 0)]
	public void FromBytes_BytesOutsideTheTotal_StaysBetweenZeroAndOne(long downloaded, long total, double expected) =>
		Assert.Equal(expected, DownloadProgress.FromBytes(downloaded, total));

	[Theory]
	[InlineData(0, 0)]
	[InlineData(0.4, 0.4)]
	[InlineData(1, 1)]
	[InlineData(1.2, 1)]
	[InlineData(-0.1, 0)]
	public void FromShare_AnyShare_StaysBetweenZeroAndOne(double share, double expected) =>
		Assert.Equal(expected, DownloadProgress.FromShare(share));
}

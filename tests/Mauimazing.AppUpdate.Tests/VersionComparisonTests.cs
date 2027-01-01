namespace Mauimazing.AppUpdate.Tests;

public sealed class VersionComparisonTests
{
	[Theory]
	[InlineData("1.3", "1.2", 1)]
	[InlineData("1.2", "1.3", -1)]
	[InlineData("1.10.0", "1.9.9", 1)]
	[InlineData("2", "10", -1)]
	[InlineData("1.2.3.4.6", "1.2.3.4.5", 1)]
	public void Compare_DifferentNumbers_ComparesPartByPart(string left, string right, int expected) =>
		Assert.Equal(expected, VersionComparison.Compare(left, right));

	[Theory]
	[InlineData("1.2", "1.2.0")]
	[InlineData("1.2.0.0", "1.2")]
	[InlineData("01.2", "1.02")]
	public void Compare_MissingParts_CountAsZero(string left, string right) =>
		Assert.Equal(0, VersionComparison.Compare(left, right));

	[Theory]
	[InlineData("1.2.1", "1.2", 1)]
	[InlineData("1.2", "1.2.1", -1)]
	public void Compare_AdditionalPart_IsHigher(string left, string right, int expected) =>
		Assert.Equal(expected, VersionComparison.Compare(left, right));

	[Theory]
	[InlineData("1.2-beta", "1.1")]
	[InlineData("1.2", "v1.1")]
	[InlineData("1..2", "1.1")]
	[InlineData("1.2", "")]
	[InlineData("-1.2", "1.1")]
	public void Compare_NotPeriodSeparatedNumbers_ThrowsUnknownWithBothVersions(string left, string right)
	{
		var exception = Assert.Throws<AppUpdateException>(() => VersionComparison.Compare(left, right));

		Assert.Equal(AppUpdateError.Unknown, exception.Error);
		Assert.Contains($"\"{left}\"", exception.Message, StringComparison.Ordinal);
		Assert.Contains($"\"{right}\"", exception.Message, StringComparison.Ordinal);
	}
}

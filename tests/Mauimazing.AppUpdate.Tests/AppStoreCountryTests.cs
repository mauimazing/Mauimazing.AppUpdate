using System.Globalization;

namespace Mauimazing.AppUpdate.Tests;

public sealed class AppStoreCountryTests
{
	[Theory]
	[InlineData("DEU", "DE")]
	[InlineData("USA", "US")]
	[InlineData("AUT", "AT")]
	[InlineData("CHN", "CN")]
	[InlineData("GBR", "GB")]
	public void GetCode_Storefront_IsItsTwoLetterCode(string storefront, string expected) =>
		Assert.Equal(expected, AppStoreCountry.GetCode(storefront, region: "FR"));

	[Fact]
	public void GetCode_StorefrontOfKosovo_HasACodeOfApple() =>
		Assert.Equal("XK", AppStoreCountry.GetCode("XKS", region: null));

	[Fact]
	public void GetCode_EveryIsoRegionOfDotNet_HasTheSameCode()
	{
		string[] codesOutsideIso = ["DG", "EA", "IC", "XK"];

		var regions = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
			.Select(static culture => new RegionInfo(culture.Name))
			.Where(static region => region.TwoLetterISORegionName is [>= 'A' and <= 'Z', >= 'A' and <= 'Z'])
			.Where(region => !codesOutsideIso.Contains(region.TwoLetterISORegionName))
			.DistinctBy(static region => region.TwoLetterISORegionName)
			.ToList();

		Assert.NotEmpty(regions);
		Assert.All(regions, static region =>
			Assert.Equal(region.TwoLetterISORegionName, AppStoreCountry.GetCode(region.ThreeLetterISORegionName, region: null)));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("ZZZ")]
	[InlineData("DE")]
	public void GetCode_NoKnownStorefront_IsTheRegionOfTheDevice(string? storefront) =>
		Assert.Equal("CH", AppStoreCountry.GetCode(storefront, region: "CH"));

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("419")]
	[InlineData("D&")]
	public void GetCode_NoStorefrontAndNoCountryAsRegion_IsNull(string? region) =>
		Assert.Null(AppStoreCountry.GetCode(storefront: null, region));
}

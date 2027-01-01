using System.Globalization;
using System.Net;
using System.Text;

namespace Mauimazing.AppUpdate.Tests;

public sealed class AppStoreLookupTests
{
	private const string IOSAnswer = """



		{
		 "resultCount":1,
		 "results": [
		{"features":["iosUniversal"], "supportedDevices":["iPhone5s-iPhone5s", "iPadAir-iPadAir"], "advisories":[], "kind":"software", "averageUserRating":4.658220000000000027284841053187847137451171875,
		"trackViewUrl":"https://apps.apple.com/de/app/beispiel-f%C3%BCr-notizen/id1234567890?uo=4", "price":0.00, "bundleId":"com.example.notes", "releaseDate":"2015-02-12T03:47:40Z", "trackId":1234567890, "trackName":"Beispiel für Notizen",
		"minimumOsVersion":"18.4", "currentVersionReleaseDate":"2026-12-21T14:25:02Z", "releaseNotes":"Fixes.\n", "version":"7.8", "wrapperType":"software"}]
		}


		""";

	private const string MacAnswer = """



		{
		 "resultCount":1,
		 "results": [
		{"features":["iosUniversal"], "supportedDevices":["MacDesktop-MacDesktop"], "advisories":[], "kind":"software",
		"trackViewUrl":"https://apps.apple.com/de/app/beispiel-f%C3%BCr-notizen/id1234567890?uo=4", "price":0.00, "bundleId":"com.example.notes", "releaseDate":"2015-02-12T03:47:40Z", "trackId":1234567890, "trackName":"Beispiel für Notizen",
		"minimumOsVersion":"15.4", "currentVersionReleaseDate":"2026-12-28T09:34:41Z", "version":"7.6.1", "wrapperType":"software"}]
		}


		""";

	private static readonly DateTimeOffset _now = new(2026, 12, 31, 12, 0, 0, TimeSpan.Zero);

	private static readonly AppStoreQuery _iosQuery = new(
		BundleId: "com.example.notes",
		InstalledVersion: "7.7",
		OSVersion: "26.1",
		Country: "DE",
		IsMac: false);

	[Fact]
	public async Task AskAsync_HigherVersionInTheAppStore_IsAvailable()
	{
		var answer = await AskAsync(_iosQuery, IOSAnswer);

		Assert.Equal(AppUpdateStatus.Available, answer.Info.Status);
		Assert.Equal("7.8", answer.Info.AvailableVersion);
		Assert.Equal(9, answer.Info.DaysAvailable);
		Assert.True(answer.Info.IsImmediateAllowed);
		Assert.False(answer.Info.IsFlexibleAllowed);
		Assert.Null(answer.Info.AvailableBuild);
		Assert.Null(answer.Info.Priority);
		Assert.False(answer.Info.IsMandatory);
	}

	[Fact]
	public async Task AskAsync_HigherVersionOfTheMacEntry_IsAvailable()
	{
		var answer = await AskAsync(_iosQuery with { InstalledVersion = "7.6", OSVersion = "15.4.0", IsMac = true }, MacAnswer);

		Assert.Equal(AppUpdateStatus.Available, answer.Info.Status);
		Assert.Equal("7.6.1", answer.Info.AvailableVersion);
		Assert.Equal(3, answer.Info.DaysAvailable);
	}

	[Theory]
	[InlineData("7.8", "26.1")]
	[InlineData("7.8.0", "26.1")]
	[InlineData("7.9", "26.1")]
	[InlineData("7.7", "18.3.2")]
	public async Task AskAsync_NoHigherVersionForThisDevice_IsUpToDateWithoutAnyOtherValue(string installedVersion, string osVersion)
	{
		var answer = await AskAsync(_iosQuery with { InstalledVersion = installedVersion, OSVersion = osVersion }, IOSAnswer);

		Assert.Equal(AppUpdateStatus.UpToDate, answer.Info.Status);
		Assert.Null(answer.Info.AvailableVersion);
		Assert.Null(answer.Info.AvailableBuild);
		Assert.Null(answer.Info.DaysAvailable);
		Assert.Null(answer.Info.Priority);
		Assert.False(answer.Info.IsMandatory);
		Assert.False(answer.Info.IsImmediateAllowed);
		Assert.False(answer.Info.IsFlexibleAllowed);
	}

	[Fact]
	public async Task AskAsync_InstalledVersionWithLetters_ThrowsUnknownWithBothVersions()
	{
		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => AskAsync(_iosQuery with { InstalledVersion = "7.7-beta" }, IOSAnswer));

		Assert.Equal(AppUpdateError.Unknown, exception.Error);
		Assert.Contains("7.7-beta", exception.Message, StringComparison.Ordinal);
		Assert.Contains("7.8", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData("2026-12-21T14:25:02Z", 0)]
	[InlineData("2026-12-22T14:25:01Z", 0)]
	[InlineData("2026-12-22T14:25:02Z", 1)]
	[InlineData("2027-01-04T14:25:01Z", 13)]
	[InlineData("2026-12-20T00:00:00Z", 0)]
	public async Task AskAsync_Release_CountsFullDays(string now, int expected)
	{
		var answer = await AskAsync(_iosQuery, IOSAnswer, DateTimeOffset.Parse(now, CultureInfo.InvariantCulture));

		Assert.Equal(expected, answer.Info.DaysAvailable);
	}

	[Theory]
	[InlineData("\"currentVersionReleaseDate\":\"2026-12-21T14:25:02Z\", ")]
	[InlineData("\"minimumOsVersion\":\"18.4\", ")]
	public async Task AskAsync_AnswerWithoutADetail_IsStillAvailable(string detail)
	{
		var answer = await AskAsync(_iosQuery, IOSAnswer.Replace(detail, "", StringComparison.Ordinal));

		Assert.Equal(AppUpdateStatus.Available, answer.Info.Status);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task AskAsync_NoEntry_ThrowsAppNotFound(bool isMac)
	{
		var exception = await Assert.ThrowsAsync<AppUpdateException>(() =>
			AskAsync(_iosQuery with { IsMac = isMac }, "\n\n\n{\n \"resultCount\":0,\n \"results\": []\n}\n\n\n"));

		Assert.Equal(AppUpdateError.AppNotFound, exception.Error);
		Assert.Contains("com.example.notes", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public async Task AskAsync_OnIOSWithAMacAppAlone_ThrowsAppNotFound()
	{
		var macApp = MacAnswer.Replace("\"kind\":\"software\"", "\"kind\":\"mac-software\"", StringComparison.Ordinal);

		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => AskAsync(_iosQuery, macApp));

		Assert.Equal(AppUpdateError.AppNotFound, exception.Error);
	}

	[Fact]
	public async Task AskAsync_OnMacCatalystWithAMacApp_IsAvailable()
	{
		var macApp = MacAnswer.Replace("\"kind\":\"software\"", "\"kind\":\"mac-software\"", StringComparison.Ordinal);

		var answer = await AskAsync(_iosQuery with { InstalledVersion = "7.6", IsMac = true }, macApp);

		Assert.Equal(AppUpdateStatus.Available, answer.Info.Status);
	}

	[Theory]
	[InlineData("")]
	[InlineData("<html><body>Sign in to the network</body></html>")]
	[InlineData("[]")]
	[InlineData("{}")]
	[InlineData("{\"resultCount\":1,\"results\":{}}")]
	[InlineData("{\"resultCount\":1,\"results\":[1]}")]
	[InlineData("{\"resultCount\":1,\"results\":[{\"trackViewUrl\":\"https://apps.apple.com/de/app/id1\"}]}")]
	[InlineData("{\"resultCount\":1,\"results\":[{\"version\":2,\"trackViewUrl\":\"https://apps.apple.com/de/app/id1\"}]}")]
	[InlineData("{\"resultCount\":1,\"results\":[{\"version\":\"2.0\"}]}")]
	[InlineData("{\"resultCount\":1,\"results\":[{\"version\":\"2.0\",\"trackViewUrl\":\"id1\"}]}")]
	public async Task AskAsync_UnreadableAnswer_ThrowsStoreUnavailable(string text)
	{
		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => AskAsync(_iosQuery, text));

		Assert.Equal(AppUpdateError.StoreUnavailable, exception.Error);
	}

	[Theory]
	[InlineData(HttpStatusCode.BadRequest)]
	[InlineData(HttpStatusCode.Forbidden)]
	[InlineData(HttpStatusCode.ServiceUnavailable)]
	public async Task AskAsync_ErrorStatus_ThrowsStoreUnavailableWithTheStatus(HttpStatusCode statusCode)
	{
		using var client = new HttpClient(new StubHandler((_, _) => Task.FromResult(CreateResponse("", statusCode))));

		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => AskAsync(client));

		Assert.Equal(AppUpdateError.StoreUnavailable, exception.Error);
		Assert.Contains(((int)statusCode).ToString(CultureInfo.InvariantCulture), exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public async Task AskAsync_NoNetwork_ThrowsStoreUnavailable()
	{
		var cause = new HttpRequestException("The Internet connection appears to be offline.");
		using var client = new HttpClient(new StubHandler((_, _) => Task.FromException<HttpResponseMessage>(cause)));

		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => AskAsync(client));

		Assert.Equal(AppUpdateError.StoreUnavailable, exception.Error);
		Assert.Same(cause, exception.InnerException);
	}

	[Fact]
	public async Task AskAsync_Timeout_ThrowsStoreUnavailable()
	{
		using var client = new HttpClient(new StubHandler(WaitForCancellationAsync)) { Timeout = TimeSpan.FromMilliseconds(20) };

		var exception = await Assert.ThrowsAsync<AppUpdateException>(() => AskAsync(client));

		Assert.Equal(AppUpdateError.StoreUnavailable, exception.Error);
	}

	[Fact]
	public async Task AskAsync_TokenCanceledDuringTheRequest_CancelsTheRequest()
	{
		using var cancellation = new CancellationTokenSource();
		var isRequestCanceled = false;

		using var client = new HttpClient(new StubHandler(async (request, cancellationToken) =>
		{
			await cancellation.CancelAsync();
			isRequestCanceled = cancellationToken.IsCancellationRequested;

			return await WaitForCancellationAsync(request, cancellationToken);
		}));

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => AppStoreLookup.AskAsync(client, _iosQuery, _now, cancellation.Token));

		Assert.True(isRequestCanceled);
	}

	[Fact]
	public async Task GetPageOfUpdate_UpdateAvailable_IsTheLinkOfTheAnswerInTheAppStoreApp()
	{
		var answer = await AskAsync(_iosQuery, IOSAnswer);

		Assert.Equal(
			"itms-apps://apps.apple.com/de/app/beispiel-f%C3%BCr-notizen/id1234567890?uo=4",
			answer.GetPageOfUpdate().AbsoluteUri);
	}

	[Fact]
	public async Task GetPageOfUpdate_NoUpdate_ThrowsUpdateNotAvailable()
	{
		var answer = await AskAsync(_iosQuery with { InstalledVersion = "7.8" }, IOSAnswer);

		var exception = Assert.Throws<AppUpdateException>(() => answer.GetPageOfUpdate());

		Assert.Equal(AppUpdateError.UpdateNotAvailable, exception.Error);
	}

	[Fact]
	public async Task AskAsync_OnIOS_SearchesTheCountryForTheBundleId() =>
		Assert.Equal(
			"https://itunes.apple.com/lookup?bundleId=com.example.notes&country=DE",
			await GetRequestAsync(_iosQuery));

	[Fact]
	public async Task AskAsync_OnMacCatalyst_SearchesForDesktopSoftware() =>
		Assert.Equal(
			"https://itunes.apple.com/lookup?bundleId=com.example.notes&country=DE&entity=desktopSoftware",
			await GetRequestAsync(_iosQuery with { IsMac = true }));

	[Fact]
	public async Task AskAsync_WithoutCountry_LeavesItOut() =>
		Assert.Equal(
			"https://itunes.apple.com/lookup?bundleId=com.example.notes",
			await GetRequestAsync(_iosQuery with { Country = null }));

	private static async Task<string?> GetRequestAsync(AppStoreQuery query)
	{
		string? request = null;

		using var client = new HttpClient(new StubHandler((message, _) =>
		{
			request = message.RequestUri?.AbsoluteUri;

			return Task.FromResult(CreateResponse(IOSAnswer));
		}));

		await AppStoreLookup.AskAsync(client, query, _now, TestContext.Current.CancellationToken);

		return request;
	}

	private static async Task<AppStoreAnswer> AskAsync(AppStoreQuery query, string answer, DateTimeOffset? now = null)
	{
		using var client = new HttpClient(new StubHandler((_, _) => Task.FromResult(CreateResponse(answer))));

		return await AppStoreLookup.AskAsync(client, query, now ?? _now, TestContext.Current.CancellationToken);
	}

	private static Task<AppStoreAnswer> AskAsync(HttpClient client) =>
		AppStoreLookup.AskAsync(client, _iosQuery, _now, TestContext.Current.CancellationToken);

	private static async Task<HttpResponseMessage> WaitForCancellationAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		await Task.Delay(Timeout.Infinite, cancellationToken);

		return CreateResponse(IOSAnswer);
	}

	private static HttpResponseMessage CreateResponse(string text, HttpStatusCode statusCode = HttpStatusCode.OK) =>
		new(statusCode) { Content = new StringContent(text, Encoding.UTF8, "text/javascript") };

	private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
	{
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
			send(request, cancellationToken);
	}
}

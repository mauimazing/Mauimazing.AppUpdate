using System.Globalization;
using System.Text.Json;

namespace Mauimazing.AppUpdate;

internal sealed record AppStoreEntry(string Version, Uri Page, string? MinimumOSVersion, DateTimeOffset? ReleaseDate, bool IsForMacOnly)
{
	public static AppStoreEntry? Read(string json)
	{
		try
		{
			using var document = JsonDocument.Parse(json);

			if (document.RootElement.ValueKind != JsonValueKind.Object
				|| !document.RootElement.TryGetProperty("results", out var results)
				|| results.ValueKind != JsonValueKind.Array)
			{
				throw CreateUnreadableException();
			}

			return results.GetArrayLength() == 0 ? null : Read(results[0]);
		}
		catch (JsonException exception)
		{
			throw CreateUnreadableException(exception);
		}
	}

	private static AppStoreEntry Read(JsonElement entry)
	{
		if (entry.ValueKind != JsonValueKind.Object
			|| GetString(entry, "version") is not { } version
			|| !Uri.TryCreate(GetString(entry, "trackViewUrl"), UriKind.Absolute, out var page))
		{
			throw CreateUnreadableException();
		}

		return new AppStoreEntry(
			version,
			page,
			GetString(entry, "minimumOsVersion"),
			GetDate(entry, "currentVersionReleaseDate"),
			IsForMacOnly: GetString(entry, "kind") == "mac-software");
	}

	private static string? GetString(JsonElement element, string name) =>
		element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

	private static DateTimeOffset? GetDate(JsonElement element, string name) =>
		DateTimeOffset.TryParse(GetString(element, name), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date) ? date : null;

	private static AppUpdateException CreateUnreadableException(Exception? cause = null) =>
		new(AppUpdateError.StoreUnavailable, "The App Store gave an answer that the plugin can't read.", cause);
}

namespace Mauimazing.AppUpdate;

internal static class AppStoreLookup
{
	public static async Task<AppStoreAnswer> AskAsync(HttpClient client, AppStoreQuery query, DateTimeOffset now, CancellationToken cancellationToken)
	{
		var entry = AppStoreEntry.Read(await RequestAsync(client, query, cancellationToken).ConfigureAwait(false));

		if (entry is null || (entry.IsForMacOnly && !query.IsMac))
		{
			throw new AppUpdateException(
				AppUpdateError.AppNotFound,
				$"The App Store has no app with the bundle ID \"{query.BundleId}\". (country {query.Country ?? "unknown"})");
		}

		return new AppStoreAnswer(CreateInfo(entry, query, now), entry.Page);
	}

	private static async Task<string> RequestAsync(HttpClient client, AppStoreQuery query, CancellationToken cancellationToken)
	{
		try
		{
			return await client.GetStringAsync(CreateRequestUri(query), cancellationToken).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is HttpRequestException
			|| (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
		{
			throw new AppUpdateException(
				AppUpdateError.StoreUnavailable,
				$"The App Store doesn't answer. ({exception.GetType().Name}: {exception.Message})",
				exception);
		}
	}

	private static Uri CreateRequestUri(AppStoreQuery query)
	{
		var country = query.Country is null ? "" : $"&country={query.Country}";
		var entity = query.IsMac ? "&entity=desktopSoftware" : "";

		return new Uri($"https://itunes.apple.com/lookup?bundleId={Uri.EscapeDataString(query.BundleId)}{country}{entity}");
	}

	private static AppUpdateInfo CreateInfo(AppStoreEntry entry, AppStoreQuery query, DateTimeOffset now)
	{
		if (VersionComparison.Compare(entry.Version, query.InstalledVersion) <= 0 || NeedsNewerOS(entry, query))
		{
			return new AppUpdateInfo { Status = AppUpdateStatus.UpToDate };
		}

		return new AppUpdateInfo
		{
			Status = AppUpdateStatus.Available,
			AvailableVersion = entry.Version,
			DaysAvailable = entry.ReleaseDate is { } releaseDate ? Math.Max(0, (now - releaseDate).Days) : null,
			IsImmediateAllowed = true,
		};
	}

	private static bool NeedsNewerOS(AppStoreEntry entry, AppStoreQuery query) =>
		entry.MinimumOSVersion is { } minimum && VersionComparison.Compare(minimum, query.OSVersion) > 0;
}

namespace Mauimazing.AppUpdate;

internal sealed record AppStoreAnswer(AppUpdateInfo Info, Uri Page)
{
	private const string AppStoreScheme = "itms-apps";

	public Uri GetPageOfUpdate() =>
		Info.Status == AppUpdateStatus.Available
			? new UriBuilder(Page) { Scheme = AppStoreScheme, Port = -1 }.Uri
			: throw new AppUpdateException(AppUpdateError.UpdateNotAvailable, "The App Store has no update for this app on this device.");
}

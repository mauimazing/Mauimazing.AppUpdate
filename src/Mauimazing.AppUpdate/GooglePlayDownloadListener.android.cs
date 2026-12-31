using Xamarin.Google.Android.Play.Core.AppUpdate.Install;

namespace Mauimazing.AppUpdate;

internal sealed class GooglePlayDownloadListener(GooglePlayDownload download) : Java.Lang.Object, IInstallStateUpdatedListener
{
	public void OnStateUpdate(InstallState? state)
	{
		if (state is not null)
		{
			download.Update(
				(GooglePlayInstallStatus)state.InstallStatus(),
				state.BytesDownloaded(),
				state.TotalBytesToDownload(),
				state.InstallErrorCode());
		}
	}
}

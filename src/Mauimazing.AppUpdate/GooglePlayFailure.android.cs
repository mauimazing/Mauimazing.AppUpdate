using Xamarin.Google.Android.Play.Core.AppUpdate.Install;

namespace Mauimazing.AppUpdate;

internal static class GooglePlayFailure
{
	public static AppUpdateException CreateException(Java.Lang.Throwable throwable) =>
		FindInstallException(throwable) is { } exception
			? GooglePlayUpdate.CreateException(exception.ErrorCode, exception)
			: GooglePlayUpdate.CreateNoAnswerException(throwable);

	private static InstallException? FindInstallException(Java.Lang.Throwable? throwable)
	{
		for (var depth = 0; throwable is not null && depth < 5; depth++)
		{
			if (throwable is InstallException exception)
			{
				return exception;
			}

			throwable = throwable.Cause;
		}

		return null;
	}
}

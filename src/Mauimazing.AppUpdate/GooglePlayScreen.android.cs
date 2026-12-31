using Android.Gms.Extensions;
using Xamarin.Google.Android.Play.Core.AppUpdate;
using PlayUpdateInfo = Xamarin.Google.Android.Play.Core.AppUpdate.AppUpdateInfo;

namespace Mauimazing.AppUpdate;

internal sealed class GooglePlayScreen : Java.Lang.Object, Application.IActivityLifecycleCallbacks
{
	private const string HostClassName = "com.google.android.play.core.common.PlayCoreDialogWrapperActivity";

	private readonly TaskCompletionSource _closedWithoutResult = new(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly Application _application;

	private readonly Android.Gms.Tasks.Task _flow;

	private Activity? _host;

	private GooglePlayScreen(Application application, Android.Gms.Tasks.Task flow)
	{
		_application = application;
		_flow = flow;
	}

	public static GooglePlayScreen Open(IAppUpdateManager manager, PlayUpdateInfo update, int updateType)
	{
		if (Platform.CurrentActivity is not { Application: { } application } activity)
		{
			throw new InvalidOperationException("The app has no activity to start the update from.");
		}

		var flow = manager.StartUpdateFlow(update, activity, AppUpdateOptions.DefaultOptions(updateType))
			?? throw new AppUpdateException(AppUpdateError.Unknown, "Google Play returned no result for the start of the update.");

		var screen = new GooglePlayScreen(application, flow);

		application.RegisterActivityLifecycleCallbacks(screen);

		return screen;
	}

	public async Task<int?> WaitForResultAsync(CancellationToken cancellationToken)
	{
		try
		{
			var result = _flow.AsAsync<Java.Lang.Integer>();

			await Task.WhenAny(result, _closedWithoutResult.Task).WaitAsync(cancellationToken).ConfigureAwait(false);

			return _closedWithoutResult.Task.IsCompleted
				? null
				: (await result.ConfigureAwait(false)).IntValue();
		}
		catch (Java.Lang.Throwable throwable)
		{
			throw GooglePlayFailure.CreateException(throwable);
		}
		finally
		{
			MainThread.BeginInvokeOnMainThread(StopWatching);
		}
	}

	public void OnActivityCreated(Activity activity, Bundle? savedInstanceState)
	{
		if (activity.Class.Name == HostClassName)
		{
			_host = activity;
		}
	}

	public void OnActivityStarted(Activity activity)
	{
	}

	public void OnActivityResumed(Activity activity)
	{
	}

	public void OnActivityPaused(Activity activity)
	{
	}

	public void OnActivityStopped(Activity activity)
	{
	}

	public void OnActivitySaveInstanceState(Activity activity, Bundle outState)
	{
	}

	public void OnActivityDestroyed(Activity activity)
	{
		if (activity.Equals(_host) && activity.IsFinishing && !_flow.IsComplete)
		{
			_closedWithoutResult.TrySetResult();
		}
	}

	private void StopWatching()
	{
		_application.UnregisterActivityLifecycleCallbacks(this);
		_host = null;
	}
}

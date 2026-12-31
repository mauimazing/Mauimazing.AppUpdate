namespace Mauimazing.AppUpdate;

/// <summary>
/// Asks the app store of the platform for a newer version of the app and updates the app to it.
/// </summary>
/// <remarks>
/// Use <see cref="AppUpdater.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingAppUpdate(MauiAppBuilder)"/> and inject
/// <see cref="IAppUpdater"/>.
/// </remarks>
public interface IAppUpdater
{
	/// <summary>
	/// Gets a value indicating whether an update can arrive through the app store on this device.
	/// </summary>
	/// <remarks>
	/// <para>
	/// On Android, <see langword="true"/> when the Play Store is installed and turned on. Always
	/// <see langword="false"/> on iOS, Mac Catalyst and Windows.
	/// </para>
	/// <para>
	/// The value says nothing about where this build of the app came from. For a build that Google Play doesn't know,
	/// <see cref="CheckForUpdateAsync(CancellationToken)"/> fails with <see cref="AppUpdateError.AppNotFound"/>.
	/// </para>
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Asks the app store whether it has a newer version of the app.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the check.</param>
	/// <returns>The answer of the store.</returns>
	/// <remarks>
	/// The plugin shows nothing to the user and starts nothing. Your app decides what to do with the answer. You can call
	/// this method from any thread, also while an update runs.
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// No update can arrive on this device. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="AppUpdateException">
	/// The store couldn't answer. <see cref="AppUpdateException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<AppUpdateInfo> CheckForUpdateAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Hands over to the app store, which updates the app.
	/// </summary>
	/// <param name="cancellationToken">
	/// A token to stop waiting. A screen that the store already shows stays open, and an update that already runs
	/// continues.
	/// </param>
	/// <returns>A task that completes when the store reports that the update went through.</returns>
	/// <remarks>
	/// <para>
	/// On Android, this method runs an immediate update: Google Play covers the app, installs the new version and
	/// restarts the app. Because of the restart, the call usually doesn't return, so save the state of your app before
	/// it. The method also resumes an immediate update that is <see cref="AppUpdateStatus.InProgress"/>.
	/// </para>
	/// <para>
	/// The method asks the store again by itself, so you don't have to call
	/// <see cref="CheckForUpdateAsync(CancellationToken)"/> right before it. You can call it from any thread. Only one
	/// update can run at a time.
	/// </para>
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// No update can arrive on this device. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another call that updates the app hasn't ended, or the app has no activity to start the update from.
	/// </exception>
	/// <exception cref="AppUpdateException">
	/// The store has no update or couldn't run it. <see cref="AppUpdateException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user declined the update, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task StartUpdateAsync(CancellationToken cancellationToken = default);
}

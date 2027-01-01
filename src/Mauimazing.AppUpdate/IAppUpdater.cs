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
	/// <see langword="true"/> on iOS and Mac Catalyst. On Windows, <see langword="true"/> for an app that runs as an MSIX
	/// package, and <see langword="false"/> for an unpackaged app.
	/// </para>
	/// <para>
	/// The value says nothing about where this build of the app came from. For an app that the store doesn't know,
	/// <see cref="CheckForUpdateAsync(CancellationToken)"/> fails with <see cref="AppUpdateError.AppNotFound"/>.
	/// </para>
	/// <para>
	/// The App Store has no flexible update. On iOS and Mac Catalyst,
	/// <see cref="DownloadUpdateAsync(IProgress{double}, CancellationToken)"/> and
	/// <see cref="InstallUpdateAsync(CancellationToken)"/> fail with <see cref="FeatureNotSupportedException"/>, although
	/// this value is <see langword="true"/>.
	/// </para>
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Asks the app store whether it has a newer version of the app.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the check.</param>
	/// <returns>The answer of the store.</returns>
	/// <remarks>
	/// <para>
	/// The plugin shows nothing to the user and starts nothing. Your app decides what to do with the answer. You can call
	/// this method from any thread, also while an update runs.
	/// </para>
	/// <para>
	/// On iOS and Mac Catalyst, this method asks Apple's public lookup service for the bundle ID of the app, in the
	/// country of the user's App Store. The answers of the service are cached, so an update can show up a day late. A
	/// version that needs a newer operating system than the device has isn't reported.
	/// </para>
	/// <para>
	/// On Windows, the Microsoft Store looks for an update at most once every 30 minutes and ten times in 24 hours. A
	/// check beyond that returns its last answer. An update of an optional package counts as an update of the app.
	/// </para>
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// No update can arrive on this device. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">On Windows, the app has no window.</exception>
	/// <exception cref="AppUpdateException">
	/// The store couldn't answer. <see cref="AppUpdateException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<AppUpdateInfo> CheckForUpdateAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Hands over to the app store, which updates the app.
	/// </summary>
	/// <param name="cancellationToken">
	/// A token to stop waiting. On Android, a screen that Google Play already shows stays open, and an update that
	/// already runs continues. On Windows, the token cancels the operation of the Microsoft Store.
	/// </param>
	/// <returns>
	/// A task that completes when Google Play or the Microsoft Store reports that the update went through, or when the
	/// App Store has opened.
	/// </returns>
	/// <remarks>
	/// <para>
	/// On Android, this method runs an immediate update: Google Play covers the app, installs the new version and
	/// restarts the app. Because of the restart, the call usually doesn't return, so save the state of your app before
	/// it. The method also resumes an immediate update that is <see cref="AppUpdateStatus.InProgress"/>.
	/// </para>
	/// <para>
	/// On iOS and Mac Catalyst, an app can't be updated from inside the app. This method opens the page of the app in the
	/// App Store, where the user taps Update. The call doesn't tell you whether the user does.
	/// </para>
	/// <para>
	/// On Windows, the Microsoft Store downloads and installs the update. Windows asks the user in a dialog of its own
	/// before the download and again before the installation. The installation usually closes the app, so save its state
	/// before the call.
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
	/// Another call that updates the app hasn't ended, or the app has no activity or window to start the update from.
	/// </exception>
	/// <exception cref="AppUpdateException">
	/// The store has no update or couldn't run it. <see cref="AppUpdateException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user declined the update, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task StartUpdateAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Downloads an update while the user keeps using the app.
	/// </summary>
	/// <param name="progress">
	/// Receives the downloaded share of the update, from 0 to 1. Nothing arrives while the store doesn't tell the size of
	/// the update.
	/// </param>
	/// <param name="cancellationToken">
	/// A token to stop waiting. On Android, the download continues, because Google Play offers no way to stop it, and the
	/// next call of this method joins it. On Windows, the token cancels the download.
	/// </param>
	/// <returns>A task that completes when the update is downloaded.</returns>
	/// <remarks>
	/// <para>
	/// On Android, this method runs a flexible update: Google Play asks the user in a dialog and downloads the update in
	/// the background. When the method completes, call <see cref="InstallUpdateAsync(CancellationToken)"/> at a moment
	/// that suits the user. The method joins a download that is running, and it completes at once when the update is
	/// already downloaded.
	/// </para>
	/// <para>
	/// On iOS and Mac Catalyst, the call fails with <see cref="FeatureNotSupportedException"/>, because the App Store has
	/// no flexible update. <see cref="AppUpdateInfo.IsFlexibleAllowed"/> is <see langword="false"/> there.
	/// </para>
	/// <para>
	/// On Windows, the Microsoft Store downloads the update after the user agreed in a dialog of Windows. The plugin
	/// remembers the download only while the app runs. After a restart of the app, call this method again before
	/// <see cref="InstallUpdateAsync(CancellationToken)"/>.
	/// </para>
	/// <para>
	/// The method asks the store again by itself. You can call it from any thread. Only one update can run at a time.
	/// </para>
	/// <para>
	/// To resume an immediate update that the user left halfway on Android, call
	/// <see cref="StartUpdateAsync(CancellationToken)"/> instead. This method would wait for a flexible download that
	/// doesn't run.
	/// </para>
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// No update can arrive on this device, or its store has no flexible update.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another call that updates the app hasn't ended, or the app has no activity or window to start the update from.
	/// </exception>
	/// <exception cref="AppUpdateException">
	/// The store has no update or couldn't download it. <see cref="AppUpdateException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user declined the update or canceled the download, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task DownloadUpdateAsync(IProgress<double>? progress = null, CancellationToken cancellationToken = default);

	/// <summary>
	/// Installs an update that <see cref="DownloadUpdateAsync(IProgress{double}, CancellationToken)"/> has downloaded.
	/// </summary>
	/// <param name="cancellationToken">
	/// A token to stop waiting. On Android, an installation that Google Play has taken over continues. On Windows, the
	/// token cancels the operation of the Microsoft Store.
	/// </param>
	/// <returns>
	/// A task that completes when Google Play has taken over the installation, or when the Microsoft Store has installed
	/// the update.
	/// </returns>
	/// <remarks>
	/// <para>
	/// On Android, Google Play covers the app, installs the new version and restarts the app. Save the state of your app
	/// before the call, and don't rely on code after it. While the app is in the background, Google Play installs the
	/// update without showing anything. An installation that fails after Google Play has taken it over isn't reported.
	/// </para>
	/// <para>
	/// On Android, the update stays downloaded when the user closes the app. Call
	/// <see cref="CheckForUpdateAsync(CancellationToken)"/> when the app starts or comes back to the foreground, and offer
	/// the installation while <see cref="AppUpdateInfo.Status"/> is <see cref="AppUpdateStatus.Downloaded"/>.
	/// </para>
	/// <para>
	/// On iOS and Mac Catalyst, the call fails with <see cref="FeatureNotSupportedException"/>, because the App Store has
	/// no flexible update.
	/// </para>
	/// <para>
	/// On Windows, the method installs an update that the app has downloaded since it started. Windows asks the user in a
	/// dialog before the installation, which usually closes the app.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one update can run at a time.
	/// </para>
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// No update can arrive on this device, or its store has no flexible update.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another call that updates the app hasn't ended, or the app has no window on Windows.
	/// </exception>
	/// <exception cref="AppUpdateException">
	/// No update is downloaded, or the store couldn't install it. <see cref="AppUpdateException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user declined the installation on Windows, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task InstallUpdateAsync(CancellationToken cancellationToken = default);
}

namespace Mauimazing.AppUpdate;

/// <summary>
/// The reason the app store couldn't check for an update or run it.
/// </summary>
public enum AppUpdateError
{
	/// <summary>
	/// The store gave no specific reason, or one that the plugin doesn't recognize. A failed download or installation
	/// arrives with this value too. When the store reported a code or a state, the message of the exception has it.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// The store doesn't know this app, for example because the app isn't in the store, or because its application ID or
	/// bundle ID is wrong.
	/// </summary>
	/// <remarks>
	/// <para>
	/// On Android, Google Play answers that there is no update when it doesn't know an app. The plugin reports this value
	/// for that answer when the Play Store didn't install the app. A debug build, an app that was installed from a file
	/// and an app from another store get it too. A user whose Google Account has never installed the app from Google Play
	/// can also get this value.
	/// </para>
	/// <para>
	/// On iOS and Mac Catalyst, the App Store has no app with this bundle ID in the country of the user's App Store. On
	/// Mac Catalyst, only an app in the Mac App Store counts. A debug build with the bundle ID of an app in the App Store
	/// doesn't get this value.
	/// </para>
	/// <para>
	/// On Windows, the Microsoft Store doesn't know the app, or it has no update and the package of the app isn't signed
	/// by the Microsoft Store. A package that was installed from a file or started from Visual Studio can get this value.
	/// </para>
	/// </remarks>
	AppNotFound = 1,

	/// <summary>
	/// The app started an update, but the store has none.
	/// </summary>
	UpdateNotAvailable = 2,

	/// <summary>
	/// The store has an update but refuses to run it right now, for example because of a low battery, too little storage
	/// or a missing Wi-Fi connection.
	/// </summary>
	UpdateNotAllowed = 3,

	/// <summary>
	/// The app asked for the installation of an update that isn't downloaded.
	/// </summary>
	/// <remarks>
	/// On Windows, only an update counts that the app has downloaded since it started.
	/// </remarks>
	UpdateNotDownloaded = 4,

	/// <summary>
	/// The store couldn't be reached or doesn't answer.
	/// </summary>
	/// <remarks>
	/// On Android, a missing network connection doesn't cause this value, because Google Play can then answer that there
	/// is no update. On iOS and Mac Catalyst, it does, and so does an App Store app that can't be opened. The iOS simulator
	/// has no App Store app. On Windows, a missing network connection and a Microsoft Store service that doesn't run can
	/// cause this value.
	/// </remarks>
	StoreUnavailable = 5,
}

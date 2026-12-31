namespace Mauimazing.AppUpdate;

/// <summary>
/// The reason the app store couldn't check for an update or run it.
/// </summary>
public enum AppUpdateError
{
	/// <summary>
	/// The store gave no specific reason, or one that the plugin doesn't recognize. A failed download or installation
	/// arrives with this value too. When the store reported a code, the message of the exception has it.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// The store doesn't know this app. The build didn't come from the store, for example because it is a debug build
	/// or was installed from a file, or its application ID is wrong.
	/// </summary>
	/// <remarks>
	/// On Android, Google Play answers that there is no update when it doesn't know an app. The plugin reports this value
	/// for that answer when the Play Store didn't install the app, so an app from another store gets it too. A user whose
	/// Google Account has never installed the app from Google Play can also get this value.
	/// </remarks>
	AppNotFound = 1,

	/// <summary>
	/// The app started an update, but the store has none.
	/// </summary>
	UpdateNotAvailable = 2,

	/// <summary>
	/// The store has an update but refuses to run it right now, for example because of a low battery or too little
	/// storage.
	/// </summary>
	UpdateNotAllowed = 3,

	/// <summary>
	/// The app asked for the installation of an update that isn't downloaded.
	/// </summary>
	UpdateNotDownloaded = 4,

	/// <summary>
	/// The store couldn't be reached or doesn't answer.
	/// </summary>
	/// <remarks>
	/// On Android, a missing network connection doesn't cause this value, because Google Play can then answer that there
	/// is no update.
	/// </remarks>
	StoreUnavailable = 5,
}

namespace Mauimazing.AppUpdate;

internal enum MicrosoftStoreUpdateState
{
	Pending = 0,

	Downloading = 1,

	Deploying = 2,

	Completed = 3,

	Canceled = 4,

	OtherError = 5,

	ErrorLowBattery = 6,

	ErrorWiFiRecommended = 7,

	ErrorWiFiRequired = 8,
}

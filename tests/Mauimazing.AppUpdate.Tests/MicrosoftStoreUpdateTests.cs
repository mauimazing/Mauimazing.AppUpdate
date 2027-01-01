using System.Runtime.InteropServices;

namespace Mauimazing.AppUpdate.Tests;

public sealed class MicrosoftStoreUpdateTests
{
	[Fact]
	public void CreateInfo_UpdateForThePackage_IsAvailableAndAllowsBothKinds()
	{
		var info = MicrosoftStoreUpdate.CreateInfo([false], isSignedByStore: true);

		Assert.Equal(AppUpdateStatus.Available, info.Status);
		Assert.True(info.IsImmediateAllowed);
		Assert.True(info.IsFlexibleAllowed);
		Assert.False(info.IsMandatory);
		Assert.Null(info.AvailableVersion);
		Assert.Null(info.AvailableBuild);
		Assert.Null(info.DaysAvailable);
		Assert.Null(info.Priority);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false, true)]
	[InlineData(true, false, false)]
	public void CreateInfo_AnyPackageIsMandatory_IsMandatory(params bool[] mandatoryFlags) =>
		Assert.True(MicrosoftStoreUpdate.CreateInfo(mandatoryFlags, isSignedByStore: true).IsMandatory);

	[Fact]
	public void CreateInfo_NoUpdate_IsUpToDateWithoutAnyOtherValue()
	{
		var info = MicrosoftStoreUpdate.CreateInfo([], isSignedByStore: true);

		Assert.Equal(AppUpdateStatus.UpToDate, info.Status);
		Assert.False(info.IsMandatory);
		Assert.False(info.IsImmediateAllowed);
		Assert.False(info.IsFlexibleAllowed);
	}

	[Fact]
	public void CreateInfo_NoUpdateForAPackageFromElsewhere_ThrowsAppNotFound()
	{
		var exception = Assert.Throws<AppUpdateException>(() => MicrosoftStoreUpdate.CreateInfo([], isSignedByStore: false));

		Assert.Equal(AppUpdateError.AppNotFound, exception.Error);
	}

	[Fact]
	public void CreateInfo_UpdateForAPackageFromElsewhere_IsReported() =>
		Assert.Equal(AppUpdateStatus.Available, MicrosoftStoreUpdate.CreateInfo([false], isSignedByStore: false).Status);

	[Fact]
	public void ThrowIfUpToDate_Available_DoesNotThrow() =>
		MicrosoftStoreUpdate.ThrowIfUpToDate(new AppUpdateInfo { Status = AppUpdateStatus.Available });

	[Fact]
	public void ThrowIfUpToDate_UpToDate_ThrowsUpdateNotAvailable()
	{
		var exception = Assert.Throws<AppUpdateException>(() =>
			MicrosoftStoreUpdate.ThrowIfUpToDate(new AppUpdateInfo { Status = AppUpdateStatus.UpToDate }));

		Assert.Equal(AppUpdateError.UpdateNotAvailable, exception.Error);
	}

	[Fact]
	public void CreateNotDownloadedException_Always_IsUpdateNotDownloaded() =>
		Assert.Equal(AppUpdateError.UpdateNotDownloaded, MicrosoftStoreUpdate.CreateNotDownloadedException().Error);

	[Fact]
	public void ThrowIfNotCompleted_Completed_DoesNotThrow() =>
		MicrosoftStoreUpdate.ThrowIfNotCompleted((MicrosoftStoreUpdateState)3);

	[Fact]
	public void ThrowIfNotCompleted_Canceled_ThrowsOperationCanceled() =>
		Assert.Throws<OperationCanceledException>(() => MicrosoftStoreUpdate.ThrowIfNotCompleted((MicrosoftStoreUpdateState)4));

	[Theory]
	[InlineData(6, AppUpdateError.UpdateNotAllowed, "ErrorLowBattery")]
	[InlineData(7, AppUpdateError.UpdateNotAllowed, "ErrorWiFiRecommended")]
	[InlineData(8, AppUpdateError.UpdateNotAllowed, "ErrorWiFiRequired")]
	[InlineData(0, AppUpdateError.Unknown, "Pending")]
	[InlineData(1, AppUpdateError.Unknown, "Downloading")]
	[InlineData(2, AppUpdateError.Unknown, "Deploying")]
	[InlineData(5, AppUpdateError.Unknown, "OtherError")]
	[InlineData(42, AppUpdateError.Unknown, "42")]
	public void ThrowIfNotCompleted_AnyOtherState_HasTheMatchingErrorAndTheState(int state, AppUpdateError error, string name)
	{
		var exception = Assert.Throws<AppUpdateException>(() => MicrosoftStoreUpdate.ThrowIfNotCompleted((MicrosoftStoreUpdateState)state));

		Assert.Equal(error, exception.Error);
		Assert.EndsWith($"(Microsoft Store state {name})", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(0x803F6107, AppUpdateError.AppNotFound)]
	[InlineData(0x80080005, AppUpdateError.StoreUnavailable)]
	[InlineData(0x80080008, AppUpdateError.StoreUnavailable)]
	[InlineData(0x80070422, AppUpdateError.StoreUnavailable)]
	[InlineData(0x800706BA, AppUpdateError.StoreUnavailable)]
	[InlineData(0x800706BE, AppUpdateError.StoreUnavailable)]
	[InlineData(0x803F700C, AppUpdateError.StoreUnavailable)]
	[InlineData(0x803F9008, AppUpdateError.StoreUnavailable)]
	[InlineData(0x803F9009, AppUpdateError.StoreUnavailable)]
	[InlineData(0x80072EE2, AppUpdateError.StoreUnavailable)]
	[InlineData(0x80072EE7, AppUpdateError.StoreUnavailable)]
	[InlineData(0x80072EFD, AppUpdateError.StoreUnavailable)]
	[InlineData(0x80073CF3, AppUpdateError.Unknown)]
	[InlineData(0x80070578, AppUpdateError.Unknown)]
	[InlineData(0x80004005, AppUpdateError.Unknown)]
	public void CreateException_ErrorCode_HasTheMatchingErrorAndTheCode(uint errorCode, AppUpdateError error)
	{
		var cause = new COMException("The store failed.", unchecked((int)errorCode));

		var exception = MicrosoftStoreUpdate.CreateException(cause);

		Assert.Equal(error, exception.Error);
		Assert.Same(cause, exception.InnerException);
		Assert.EndsWith($"(Microsoft Store error code 0x{errorCode:X8})", exception.Message, StringComparison.Ordinal);
	}
}

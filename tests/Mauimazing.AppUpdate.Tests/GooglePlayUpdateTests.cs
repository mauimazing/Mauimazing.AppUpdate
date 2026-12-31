namespace Mauimazing.AppUpdate.Tests;

public sealed class GooglePlayUpdateTests
{
	[Fact]
	public void CreateInfo_UpdateAvailable_TakesEveryValueOfGooglePlay()
	{
		var info = CreateInfo(availability: 2, versionCode: 1204, stalenessDays: 9, priority: 4, isImmediateAllowed: true);

		Assert.Equal(AppUpdateStatus.Available, info.Status);
		Assert.Equal("1204", info.AvailableBuild);
		Assert.Equal(9, info.DaysAvailable);
		Assert.Equal(4, info.Priority);
		Assert.True(info.IsImmediateAllowed);
		Assert.False(info.IsFlexibleAllowed);
		Assert.Null(info.AvailableVersion);
		Assert.False(info.IsMandatory);
	}

	[Fact]
	public void CreateInfo_FlexibleUpdateAllowedOnly_ReportsOnlyFlexible()
	{
		var info = CreateInfo(availability: 2, isFlexibleAllowed: true);

		Assert.False(info.IsImmediateAllowed);
		Assert.True(info.IsFlexibleAllowed);
	}

	[Fact]
	public void CreateInfo_UnknownStaleness_HasNoDaysAvailable() =>
		Assert.Null(CreateInfo(availability: 2, stalenessDays: null).DaysAvailable);

	[Fact]
	public void CreateInfo_NoUpdate_IsUpToDateWithoutAnyOtherValue()
	{
		var info = CreateInfo(availability: 1, installStatus: 4, versionCode: 77, stalenessDays: 3, priority: 5, isImmediateAllowed: true, isFlexibleAllowed: true);

		Assert.Equal(AppUpdateStatus.UpToDate, info.Status);
		Assert.Null(info.AvailableVersion);
		Assert.Null(info.AvailableBuild);
		Assert.Null(info.DaysAvailable);
		Assert.Null(info.Priority);
		Assert.False(info.IsMandatory);
		Assert.False(info.IsImmediateAllowed);
		Assert.False(info.IsFlexibleAllowed);
	}

	[Fact]
	public void CreateInfo_NoUpdateForAnAppFromElsewhere_ThrowsAppNotFound()
	{
		var exception = Assert.Throws<AppUpdateException>(() => CreateInfo(availability: 1, isInstalledByPlayStore: false));

		Assert.Equal(AppUpdateError.AppNotFound, exception.Error);
	}

	[Theory]
	[InlineData(2, AppUpdateStatus.Available)]
	[InlineData(3, AppUpdateStatus.InProgress)]
	public void CreateInfo_UpdateForAnAppFromElsewhere_IsReported(int availability, AppUpdateStatus status) =>
		Assert.Equal(status, CreateInfo(availability, isInstalledByPlayStore: false).Status);

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(3)]
	public void CreateInfo_UpdateTriggeredByTheApp_IsInProgress(int installStatus)
	{
		var info = CreateInfo(availability: 3, installStatus: installStatus, versionCode: 1204, stalenessDays: 9, isImmediateAllowed: true);

		Assert.Equal(AppUpdateStatus.InProgress, info.Status);
		Assert.Equal("1204", info.AvailableBuild);
		Assert.Equal(9, info.DaysAvailable);
		Assert.True(info.IsImmediateAllowed);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(3)]
	public void CreateInfo_DownloadedUpdate_IsDownloadedForAnyAvailability(int availability) =>
		Assert.Equal(AppUpdateStatus.Downloaded, CreateInfo(availability, installStatus: 11, isInstalledByPlayStore: false).Status);

	[Fact]
	public void CreateInfo_UnknownVersionCode_HasNoAvailableBuild() =>
		Assert.Null(CreateInfo(availability: 1, installStatus: 11, versionCode: 0).AvailableBuild);

	[Theory]
	[InlineData(3, 2)]
	[InlineData(3, 11)]
	[InlineData(2, 11)]
	public void CreateInfo_AnyStatusButAvailable_HasNoPriority(int availability, int installStatus) =>
		Assert.Null(CreateInfo(availability, installStatus, priority: 5).Priority);

	[Theory]
	[InlineData(0)]
	[InlineData(4)]
	public void CreateInfo_UnknownAvailability_ThrowsUnknownWithTheValue(int availability)
	{
		var exception = Assert.Throws<AppUpdateException>(() => CreateInfo(availability));

		Assert.Equal(AppUpdateError.Unknown, exception.Error);
		Assert.EndsWith($"(availability {availability})", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(-10, AppUpdateError.AppNotFound)]
	[InlineData(-5, AppUpdateError.UpdateNotAllowed)]
	[InlineData(-6, AppUpdateError.UpdateNotAllowed)]
	[InlineData(-7, AppUpdateError.UpdateNotDownloaded)]
	[InlineData(-3, AppUpdateError.StoreUnavailable)]
	[InlineData(-9, AppUpdateError.StoreUnavailable)]
	[InlineData(-2, AppUpdateError.Unknown)]
	[InlineData(-4, AppUpdateError.Unknown)]
	[InlineData(-100, AppUpdateError.Unknown)]
	[InlineData(42, AppUpdateError.Unknown)]
	public void CreateException_ErrorCode_HasTheMatchingErrorAndTheCode(int errorCode, AppUpdateError error)
	{
		var cause = new TimeoutException();

		var exception = GooglePlayUpdate.CreateException(errorCode, cause);

		Assert.Equal(error, exception.Error);
		Assert.Same(cause, exception.InnerException);
		Assert.EndsWith($"(Google Play error code {errorCode})", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateNoAnswerException_Exception_IsStoreUnavailableAndNamesTheCause()
	{
		var cause = new TimeoutException("Binder has died");

		var exception = GooglePlayUpdate.CreateNoAnswerException(cause);

		Assert.Equal(AppUpdateError.StoreUnavailable, exception.Error);
		Assert.Same(cause, exception.InnerException);
		Assert.EndsWith("(TimeoutException: Binder has died)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(AppUpdateStatus.Available)]
	[InlineData(AppUpdateStatus.InProgress)]
	[InlineData(AppUpdateStatus.Downloaded)]
	public void ThrowIfNotStartable_ImmediateUpdateAllowed_DoesNotThrow(AppUpdateStatus status) =>
		GooglePlayUpdate.ThrowIfNotStartable(new AppUpdateInfo { Status = status, IsImmediateAllowed = true });

	[Fact]
	public void ThrowIfNotStartable_UpToDate_ThrowsUpdateNotAvailable()
	{
		var exception = Assert.Throws<AppUpdateException>(() =>
			GooglePlayUpdate.ThrowIfNotStartable(new AppUpdateInfo { Status = AppUpdateStatus.UpToDate }));

		Assert.Equal(AppUpdateError.UpdateNotAvailable, exception.Error);
	}

	[Fact]
	public void ThrowIfNotStartable_OnlyFlexibleUpdateAllowed_ThrowsUpdateNotAllowed()
	{
		var exception = Assert.Throws<AppUpdateException>(() =>
			GooglePlayUpdate.ThrowIfNotStartable(new AppUpdateInfo { Status = AppUpdateStatus.Available, IsFlexibleAllowed = true }));

		Assert.Equal(AppUpdateError.UpdateNotAllowed, exception.Error);
	}

	[Theory]
	[InlineData(AppUpdateStatus.Available)]
	[InlineData(AppUpdateStatus.InProgress)]
	public void ThrowIfNotDownloadable_FlexibleUpdateAllowed_DoesNotThrow(AppUpdateStatus status) =>
		GooglePlayUpdate.ThrowIfNotDownloadable(new AppUpdateInfo { Status = status, IsFlexibleAllowed = true });

	[Fact]
	public void ThrowIfNotDownloadable_UpToDate_ThrowsUpdateNotAvailable()
	{
		var exception = Assert.Throws<AppUpdateException>(() =>
			GooglePlayUpdate.ThrowIfNotDownloadable(new AppUpdateInfo { Status = AppUpdateStatus.UpToDate }));

		Assert.Equal(AppUpdateError.UpdateNotAvailable, exception.Error);
	}

	[Fact]
	public void ThrowIfNotDownloadable_OnlyImmediateUpdateAllowed_ThrowsUpdateNotAllowed()
	{
		var exception = Assert.Throws<AppUpdateException>(() =>
			GooglePlayUpdate.ThrowIfNotDownloadable(new AppUpdateInfo { Status = AppUpdateStatus.Available, IsImmediateAllowed = true }));

		Assert.Equal(AppUpdateError.UpdateNotAllowed, exception.Error);
	}

	[Fact]
	public void ThrowIfNotCompleted_Accepted_DoesNotThrow() => GooglePlayUpdate.ThrowIfNotCompleted(-1);

	[Fact]
	public void ThrowIfNotCompleted_Declined_ThrowsOperationCanceled() =>
		Assert.Throws<OperationCanceledException>(() => GooglePlayUpdate.ThrowIfNotCompleted(0));

	[Theory]
	[InlineData(1)]
	[InlineData(17)]
	public void ThrowIfNotCompleted_AnyOtherResult_ThrowsUnknownWithTheResult(int resultCode)
	{
		var exception = Assert.Throws<AppUpdateException>(() => GooglePlayUpdate.ThrowIfNotCompleted(resultCode));

		Assert.Equal(AppUpdateError.Unknown, exception.Error);
		Assert.EndsWith($"(Google Play result {resultCode})", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void ThrowIfNotCompleted_NoResult_ThrowsUnknownWithoutAResultCode()
	{
		var exception = Assert.Throws<AppUpdateException>(() => GooglePlayUpdate.ThrowIfNotCompleted(null));

		Assert.Equal(AppUpdateError.Unknown, exception.Error);
		Assert.DoesNotContain("Google Play result", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(3)]
	[InlineData(11)]
	public void ThrowIfNotInstallable_Downloaded_DoesNotThrow(int installStatus) =>
		GooglePlayUpdate.ThrowIfNotInstallable((GooglePlayInstallStatus)installStatus);

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(5)]
	[InlineData(6)]
	public void ThrowIfNotInstallable_NotDownloaded_ThrowsUpdateNotDownloaded(int installStatus)
	{
		var exception = Assert.Throws<AppUpdateException>(() => GooglePlayUpdate.ThrowIfNotInstallable((GooglePlayInstallStatus)installStatus));

		Assert.Equal(AppUpdateError.UpdateNotDownloaded, exception.Error);
	}

	private static AppUpdateInfo CreateInfo(
		int availability,
		int installStatus = 0,
		int versionCode = 2,
		int? stalenessDays = 1,
		int priority = 0,
		bool isImmediateAllowed = false,
		bool isFlexibleAllowed = false,
		bool isInstalledByPlayStore = true) =>
		GooglePlayUpdate.CreateInfo(availability, (GooglePlayInstallStatus)installStatus, versionCode, stalenessDays, priority, isImmediateAllowed, isFlexibleAllowed, isInstalledByPlayStore);
}

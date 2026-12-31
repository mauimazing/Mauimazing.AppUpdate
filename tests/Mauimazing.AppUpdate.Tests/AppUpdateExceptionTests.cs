namespace Mauimazing.AppUpdate.Tests;

public sealed class AppUpdateExceptionTests
{
	[Fact]
	public void Constructor_WithoutError_HasUnknownError()
	{
		Assert.Equal(AppUpdateError.Unknown, new AppUpdateException().Error);
		Assert.Equal(AppUpdateError.Unknown, new AppUpdateException("message").Error);
		Assert.Equal(AppUpdateError.Unknown, new AppUpdateException("message", new InvalidOperationException()).Error);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppUpdateException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void Constructor_WithError_SetsErrorAndMessage()
	{
		var exception = new AppUpdateException(AppUpdateError.UpdateNotAllowed, "message");

		Assert.Equal(AppUpdateError.UpdateNotAllowed, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithErrorAndInnerException_SetsAll()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppUpdateException(AppUpdateError.StoreUnavailable, "message", innerException);

		Assert.Equal(AppUpdateError.StoreUnavailable, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}

namespace Mauimazing.AppUpdate;

/// <summary>
/// The exception that is thrown when the app store can't check for an update or run it.
/// </summary>
/// <remarks>
/// <see cref="Error"/> tells you why the call failed. A user who declines an update doesn't cause this exception but an
/// <see cref="OperationCanceledException"/>.
/// </remarks>
public sealed class AppUpdateException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="AppUpdateException"/> class.
	/// </summary>
	public AppUpdateException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppUpdateException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public AppUpdateException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppUpdateException"/> class with an error message and the exception
	/// that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppUpdateException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppUpdateException"/> class with the reason of the failure and an
	/// error message.
	/// </summary>
	/// <param name="error">The reason the call failed.</param>
	/// <param name="message">The message that describes the error.</param>
	public AppUpdateException(AppUpdateError error, string? message)
		: base(message)
	{
		Error = error;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppUpdateException"/> class with the reason of the failure, an error
	/// message and the exception that caused it.
	/// </summary>
	/// <param name="error">The reason the call failed.</param>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppUpdateException(AppUpdateError error, string? message, Exception? innerException)
		: base(message, innerException)
	{
		Error = error;
	}

	/// <summary>
	/// Gets the reason the call failed.
	/// </summary>
	public AppUpdateError Error { get; }
}

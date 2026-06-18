namespace Fines.Core.Exceptions;

/// <summary>
/// Thrown by the application layer when a request fails validation.
/// Surfaced to the caller as a 400 Bad Request by the API's exception handler.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}

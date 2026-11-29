namespace Ecommerce.Domain.Exceptions;

// Invalid input caught by the application (e.g. Identity rules), grouped by field: the same shape as the
// automatic model validation of the API, so clients read a single 400 format
public class ValidationException(IReadOnlyDictionary<string, string[]> errors) : Exception("One or more validation errors occurred.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

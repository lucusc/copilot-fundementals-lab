namespace OrderFlow.Core.Services;

/// <summary>
/// Thrown when order input breaks a business rule. The API returns these errors as a 400 validation problem.
/// Keys are JSON-style field paths such as <c>lines[0].unitPrice</c>.
/// </summary>
public sealed class OrderValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("The order request is not valid.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

namespace KVK.Api.Contracts;

public sealed record ApiError(
    string Code,
    string Message,
    string TraceId,
    IDictionary<string, string[]>? Errors = null)
{
    public static ApiError Validation(string traceId, IDictionary<string, string[]> errors)
        => new("validation_error", "Validation failed.", traceId, errors);

    public static ApiError Failure(string code, string message, string traceId)
        => new(code, message, traceId);
}

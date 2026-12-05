namespace Store.Domain.Common.Errors;

public record Error(string Code , string ErrorMessage ,ErrorType ErrorType)
{
    public static Error Validation(string code, string message)
        => new(code, message, ErrorType.Validation);
    public static Error NotFound(string code, string message)
        => new (code, message, ErrorType.NotFound);
    public static Error Conflict(string code, string message)
        => new (code, message, ErrorType.Conflict);
    public static Error UnAuthorized(string code, string message)
        => new (code, message, ErrorType.UnAuthorized);
    public static Error Forbidden(string code, string message)
        => new (code, message, ErrorType.Forbidden);
    public static Error Failure(string code, string message)
        => new (code, message, ErrorType.Failure);
}

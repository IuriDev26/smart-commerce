using System.Runtime.CompilerServices;
using SmartCommerce.Domain.SharedContext.Enums;

namespace SmartCommerce.Domain.SharedContext;

public sealed record Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }
    
    private Error(string code, string message, ErrorType type)
    {
        Code = code;
        Message = message;
        Type = type;
    }
    
    private static Error Create(ErrorType type, string message, string memberName, string filePath)
    {
        var code = $"{filePath}.{memberName}";
        return new Error(code, message, type);
    }

    public static Error Validation(
        string message,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = ""
    ) => Create(ErrorType.Validation, message, memberName, filePath);
    
    public static Error BusinessRuleViolation(
        string message,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = ""
    ) => Create(ErrorType.BusinessRuleViolation, message, memberName, filePath);
    
    public static Error InternalError(
        string message,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = ""
    ) => Create(ErrorType.InternalError, message, memberName, filePath);
}
using System.Text.RegularExpressions;
using SmartCommerce.Domain.IAM.Errors;

namespace SmartCommerce.Domain.SharedContext.ValueObjects;

public partial record Email : ValueObject
{
    private const string Regex = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$";

    public string Address { get; set; } = string.Empty;
    
    public override string ToString() => Address;
    public static implicit operator string(Email email) => email.ToString();

    public Email(string address)
    {
        Address = address;
    }
    
    private Email() {}

    public static Result<Email> Create(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(address))
            return EmailErrors.EmptyEmailException;
        
        if (!EmailRegex().IsMatch(address))
           return EmailErrors.InvalidFormatEmailException;
        
        return new Email(address);
    }

    [GeneratedRegex(Regex)]
    private static partial Regex EmailRegex();
}
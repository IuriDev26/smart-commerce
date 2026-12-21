using SmartCommerce.Domain.IAM.Enums;
using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.ValueObjects;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.Shared.Entities;
using Email = SmartCommerce.Domain.Shared.ValueObjects.Email;

namespace SmartCommerce.Domain.IAM.Entities;

public class User : Entity
{
    public string Name { get; } = string.Empty;
    public Email Email { get; } = null!;
    public Password Password { get; } = null!;
    public UserStatus Status { get; private set; }

    private User() { }

    private User(string name, Email email, Password password)
    {
        Name = name;
        Email = email;
        Password = password;
        Status = UserStatus.Active;
    }

    public static Result<User> Create(string name, Email email, Password password)
    {
        if (string.IsNullOrWhiteSpace(name))
            return UserErrors.InvalidName;
        
        return new User(name, email, password);
    }

    public void Block() => Status = UserStatus.Inactive;
    public void Activate() => Status = UserStatus.Active;
}
using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.IAM.ValueObjects;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.Shared.ValueObjects;
using SmartCommerce.Domain.Tests.Fakes;

namespace SmartCommerce.Domain.Tests.Builders;

public sealed class UserBuilder
{
    private const string DefaultName = "John Doe";
    private const string DefaultEmail = "john.doe@example.com";
    private const string DefaultPassword = "Password@1";

    private string? _name = DefaultName;
    private Email _email = Email.Create(DefaultEmail).Data;
    private Password _password = Password.Create(DefaultPassword, new FakePasswordHasher()).Data;

    public static UserBuilder Valid() => new();

    public UserBuilder WithName(string? name)
    {
        _name = name;
        return this;
    }

    public UserBuilder WithEmail(Email email)
    {
        _email = email;
        return this;
    }

    public UserBuilder WithPassword(Password password)
    {
        _password = password;
        return this;
    }

    public Result<User> Build() => User.Create(_name!, _email, _password);
}

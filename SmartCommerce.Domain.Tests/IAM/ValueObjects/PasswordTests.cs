using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.ValueObjects;
using SmartCommerce.Domain.Tests.Fakes;

namespace SmartCommerce.Domain.Tests.IAM.ValueObjects;

public class PasswordTests
{
    private readonly FakePasswordHasher _hasher = new();

    [Fact]
    public void Create_ShouldReturnSuccessWithHashedValue_WhenPasswordIsValid()
    {
        const string plainText = "StrongPass@1";

        var result = Password.Create(plainText, _hasher);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.NotNull(result.Data);
        Assert.Equal(_hasher.Hash(plainText), result.Data.Hash);
        Assert.NotEqual(plainText, result.Data.Hash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldReturnEmptyPasswordError_WhenPasswordIsNullOrWhiteSpace(string? invalidPassword)
    {
        var result = Password.Create(invalidPassword!, _hasher);

        Assert.True(result.IsFailure);
        Assert.Contains(PasswordErrors.EmptyPassword, result.Errors);
    }

    [Fact]
    public void Create_ShouldReturnInvalidFormatError_WhenPasswordHasLessThanEightCharacters()
    {
        const string sevenCharPassword = "Abc@123";

        var result = Password.Create(sevenCharPassword, _hasher);

        Assert.True(result.IsFailure);
        Assert.Contains(PasswordErrors.InvalidFormat, result.Errors);
    }

    [Fact]
    public void Create_ShouldReturnSuccess_WhenPasswordHasExactMinimumLength()
    {
        const string eightCharPassword = "Abc@1234";

        var result = Password.Create(eightCharPassword, _hasher);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(_hasher.Hash(eightCharPassword), result.Data.Hash);
    }

    [Theory]
    [InlineData("password@1")]
    [InlineData("Password@")]
    [InlineData("Password1")]
    public void Create_ShouldReturnInvalidFormatError_WhenPasswordIsMissingRequiredRule(string invalidPassword)
    {
        var result = Password.Create(invalidPassword, _hasher);

        Assert.True(result.IsFailure);
        Assert.Contains(PasswordErrors.InvalidFormat, result.Errors);
    }

    [Fact]
    public void CheckPassword_ShouldReturnSuccess_WhenPasswordMatches()
    {
        const string plainText = "StrongPass@1";
        var password = Password.Create(plainText, _hasher).Data;

        var result = password.CheckPassword(plainText, _hasher);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CheckPassword_ShouldReturnInvalidPasswordError_WhenPasswordDoesNotMatch()
    {
        var password = Password.Create("StrongPass@1", _hasher).Data;

        var result = password.CheckPassword("WrongPass@1", _hasher);

        Assert.True(result.IsFailure);
        Assert.Contains(PasswordErrors.InvalidPassword, result.Errors);
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenHashesAreEqual()
    {
        var password1 = Password.Create("StrongPass@1", _hasher).Data;
        var password2 = Password.Create("StrongPass@1", _hasher).Data;

        Assert.Equal(password1, password2);
        Assert.True(password1 == password2);
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenHashesAreDifferent()
    {
        var password1 = Password.Create("StrongPass@1", _hasher).Data;
        var password2 = Password.Create("AnotherPass@2", _hasher).Data;

        Assert.NotEqual(password1, password2);
        Assert.True(password1 != password2);
    }
}

using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.Shared.ValueObjects;

namespace SmartCommerce.Domain.Tests.Shared.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("user@example.com")]
    [InlineData("john.doe+tag@sub.domain.co")]
    [InlineData("USER_123@example-domain.org")]
    public void Create_ShouldReturnSuccess_WhenAddressIsValid(string validAddress)
    {
        var result = Email.Create(validAddress);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.NotNull(result.Data);
        Assert.Equal(validAddress, result.Data.Address);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldReturnEmptyEmailError_WhenAddressIsNullOrWhiteSpace(string? invalidAddress)
    {
        var result = Email.Create(invalidAddress!);

        Assert.True(result.IsFailure);
        Assert.Contains(EmailErrors.EmptyEmailException, result.Errors);
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("user@")]
    [InlineData("@example.com")]
    [InlineData("user@example")]
    [InlineData("user@example.c")]
    [InlineData("user@@example.com")]
    [InlineData("user name@example.com")]
    [InlineData("user@example.com ")]
    public void Create_ShouldReturnInvalidFormatEmailError_WhenAddressFormatIsInvalid(string invalidAddress)
    {
        var result = Email.Create(invalidAddress);

        Assert.True(result.IsFailure);
        Assert.Contains(EmailErrors.InvalidFormatEmailException, result.Errors);
    }

    [Fact]
    public void ToString_ShouldReturnAddress_WhenEmailIsValid()
    {
        const string address = "user@example.com";
        var email = Email.Create(address).Data;

        var result = email.ToString();

        Assert.Equal(address, result);
    }

    [Fact]
    public void ImplicitStringConversion_ShouldReturnAddress_WhenEmailIsValid()
    {
        const string address = "user@example.com";
        var email = Email.Create(address).Data;

        string result = email;

        Assert.Equal(address, result);
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenAddressesAreEqual()
    {
        var email1 = Email.Create("user@example.com").Data;
        var email2 = Email.Create("user@example.com").Data;

        Assert.Equal(email1, email2);
        Assert.True(email1 == email2);
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenAddressesAreDifferent()
    {
        var email1 = Email.Create("user1@example.com").Data;
        var email2 = Email.Create("user2@example.com").Data;

        Assert.NotEqual(email1, email2);
        Assert.True(email1 != email2);
    }
}

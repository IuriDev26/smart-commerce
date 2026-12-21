using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.IAM.Enums;
using SmartCommerce.Domain.IAM.Errors;
using SmartCommerce.Domain.IAM.ValueObjects;
using SmartCommerce.Domain.Shared.ValueObjects;
using SmartCommerce.Domain.Tests.Builders;
using SmartCommerce.Domain.Tests.Fakes;

namespace SmartCommerce.Domain.Tests.IAM.Entities;

public class UserTests
{
    [Fact]
    public void Create_ShouldReturnSuccess_WhenDataIsValid()
    {
        const string name = "Jane Doe";
        var email = Email.Create("jane.doe@example.com").Data;
        var password = Password.Create("StrongPass@1", new FakePasswordHasher()).Data;

        var result = User.Create(name, email, password);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.NotNull(result.Data);
        Assert.NotEqual(Guid.Empty, result.Data.Id);
        Assert.Equal(name, result.Data.Name);
        Assert.Equal(email, result.Data.Email);
        Assert.Equal(password, result.Data.Password);
        Assert.Equal(UserStatus.Active, result.Data.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldReturnInvalidNameError_WhenNameIsNullOrWhiteSpace(string? invalidName)
    {
        var builder = UserBuilder.Valid().WithName(invalidName);

        var result = builder.Build();

        Assert.True(result.IsFailure);
        Assert.Contains(UserErrors.InvalidName, result.Errors);
    }

    [Fact]
    public void Block_ShouldSetStatusToInactive_WhenUserIsActive()
    {
        var user = UserBuilder.Valid().Build().Data;

        user.Block();

        Assert.Equal(UserStatus.Inactive, user.Status);
    }

    [Fact]
    public void Block_ShouldKeepStatusInactive_WhenUserIsAlreadyInactive()
    {
        var user = UserBuilder.Valid().Build().Data;
        user.Block();

        user.Block();

        Assert.Equal(UserStatus.Inactive, user.Status);
    }

    [Fact]
    public void Activate_ShouldSetStatusToActive_WhenUserIsInactive()
    {
        var user = UserBuilder.Valid().Build().Data;
        user.Block();

        user.Activate();

        Assert.Equal(UserStatus.Active, user.Status);
    }

    [Fact]
    public void Activate_ShouldKeepStatusActive_WhenUserIsAlreadyActive()
    {
        var user = UserBuilder.Valid().Build().Data;

        user.Activate();

        Assert.Equal(UserStatus.Active, user.Status);
    }
}

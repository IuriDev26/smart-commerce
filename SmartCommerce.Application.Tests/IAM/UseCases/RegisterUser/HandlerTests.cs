using SmartCommerce.Application.Contexts.IAM.UseCases.RegisterUser;
using SmartCommerce.Application.Tests.IAM.Repositories;
using SmartCommerce.Application.Tests.Shared.Repositories;
using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.Tests.Builders;
using SmartCommerce.Domain.Tests.Fakes;

namespace SmartCommerce.Application.Tests.IAM.UseCases.RegisterUser;

public class HandlerTests
{
    private const string ValidEmail = "iuri.livi13@gmail.com";
    private const string ValidPassword = "Iuri123@#";
    private const string ValidName = "Iuri de Lima Vieira";

    private const string InvalidPassword = "123456";
    private const string InvalidEmail = "iuri@email";

    [Fact]
    public async Task ShouldRegisterUser_WhenDataIsValid()
    {
        FakePasswordHasher hasher = new();
        FakeUnitOfWork unitOfWork = new();
        FakeUserRepository userRepository = new();
        var command = new Command(ValidEmail, ValidPassword, ValidName);
        var handler = new Handler(hasher, userRepository, unitOfWork);
        var ct = CancellationToken.None;

        Result<Response> response = await handler.Handle(command, ct);
        
        Assert.True(response.IsSuccess);
        Assert.Equal(command.Name, response.Data.Name);
        Assert.Equal(command.Email, response.Data.Email);
        
        var user = Assert.Single(userRepository.Users);
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(response.Data.Id, user.Id);
        Assert.Equal(command.Name, user.Name);
        Assert.True(unitOfWork.WasCommitted);
    }
    
    [Fact]
    public async Task ShouldFail_WhenEmailIsInvalid()
    {
        FakePasswordHasher hasher = new();
        FakeUnitOfWork unitOfWork = new();
        FakeUserRepository userRepository = new();
        const string invalidEmail = "";
        var command = new Command(invalidEmail, InvalidPassword, ValidName);
        var handler = new Handler(hasher, userRepository, unitOfWork);
        var ct = CancellationToken.None;

        Result<Response> response = await handler.Handle(command, ct);
        
        Assert.True(response.IsFailure);
        Assert.NotEmpty(response.Errors);
        Assert.Empty(userRepository.Users);
        Assert.False(unitOfWork.WasCommitted);
    } 
    
    [Fact]
    public async Task ShouldFail_WhenEmailOrPasswordIsInvalid()
    {
        FakePasswordHasher hasher = new();
        FakeUnitOfWork unitOfWork = new();
        FakeUserRepository userRepository = new();
        const string invalidPassword = "";
        var command = new Command(ValidEmail, invalidPassword, ValidName);
        var handler = new Handler(hasher, userRepository, unitOfWork);
        var ct = CancellationToken.None;

        Result<Response> response = await handler.Handle(command, ct);
        
        Assert.True(response.IsFailure);
        Assert.NotEmpty(response.Errors);
        Assert.Empty(userRepository.Users);
        Assert.False(unitOfWork.WasCommitted);
    } 
    
    [Fact]
    public async Task ShouldFail_WhenUserCreationFails()
    {
        FakePasswordHasher hasher = new();
        FakeUnitOfWork unitOfWork = new();
        FakeUserRepository userRepository = new();
        const string nameThatBreakUserCreation = "";
        var command = new Command(ValidEmail, ValidPassword, nameThatBreakUserCreation);
        var handler = new Handler(hasher, userRepository, unitOfWork);
        var ct = CancellationToken.None;

        Result<Response> response = await handler.Handle(command, ct);
        
        Assert.True(response.IsFailure);
        Assert.NotEmpty(response.Errors);
        Assert.Empty(userRepository.Users);
        Assert.False(unitOfWork.WasCommitted);
    } 
    
    [Fact]
    public async Task ShouldFail_WhenUserEmailIsAlreadyRegistered()
    {
        FakePasswordHasher hasher = new();
        FakeUnitOfWork unitOfWork = new();
        FakeUserRepository userRepository = new();

        var user = UserBuilder.Valid().Build().Data;
        userRepository.Seed(user);
        
        var command = new Command(user.Email, ValidPassword, ValidName);
        var handler = new Handler(hasher, userRepository, unitOfWork);
        var ct = CancellationToken.None;
        Result<Response> response = await handler.Handle(command, ct);
        
        Assert.True(response.IsFailure);
        var error = Assert.Single(response.Errors);
        var count = userRepository.Users.Count(u => u.Email == user.Email);
        
        Assert.Equal(RegisterUserErrors.EmailAlreadyRegistered, error);
        Assert.Equal(1, count);
        Assert.False(unitOfWork.WasCommitted);
    }
}
using SmartCommerce.Application.Contexts.IAM.UseCases.RegisterUser;
using SmartCommerce.Application.Tests.IAM.Repositories;
using SmartCommerce.Application.Tests.Shared.Repositories;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.Tests.Fakes;

namespace SmartCommerce.Application.Tests.IAM.UseCases.RegisterUser;

public class HandlerTests
{
    private const string ValidEmail = "iuri.livi13@gmail.com";
    private const string ValidPassword = "Iuri123@#";
    private const string ValidName = "Iuri de Lima Vieira";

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
}
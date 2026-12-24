using SmartCommerce.Application.Contexts.IAM.Repositories;
using SmartCommerce.Application.Contexts.Shared.MediatorAbstractions;
using SmartCommerce.Application.Contexts.Shared.Repositories;
using SmartCommerce.Domain.IAM.Entities;
using SmartCommerce.Domain.IAM.Services;
using SmartCommerce.Domain.IAM.ValueObjects;
using SmartCommerce.Domain.Shared;
using SmartCommerce.Domain.Shared.ValueObjects;

namespace SmartCommerce.Application.Contexts.IAM.UseCases.RegisterUser;

public class Handler(IPasswordHasher hasher, IUserRepository repository, IUnitOfWork unitOfWork) : IHandler<Command, Response>
{
    public async ValueTask<Result<Response>> Handle(Command command, CancellationToken cancellationToken)
    {
        Result<Email> emailResult = Email.Create(command.Email);
        Result<Password> passwordResult = Password.Create(command.Password, hasher);
        var validation = Result.Combine(emailResult, passwordResult);
        if (validation.IsFailure)
            return Result.Failure<Response>(validation.Errors);

        var email = emailResult.Data;
        var password = passwordResult.Data;
        Result<User> userResult = User.Create(command.Name, email, password);

        if (userResult.IsFailure)
            return Result.Failure<Response>(userResult.Errors);
        
        var user = userResult.Data;

        if (await repository.ExistsByEmailAsync(user.Email))
            return Result.Failure<Response>(Error.BusinessRuleViolation("E-mail já cadastrado."));

        await repository.AddAsync(user);
        await unitOfWork.CommitAsync();
        
        var response = new Response(user.Id, user.Email, user.Name);
        return response;
    }
}
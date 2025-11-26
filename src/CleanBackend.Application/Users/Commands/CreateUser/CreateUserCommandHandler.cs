using CleanBackend.Application.Users.Services;
using MediatR;

namespace CleanBackend.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler(IUserService service) : IRequestHandler<CreateUserCommand, int>
{
    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var result = await service.CreateUserAsync(request.Request);
        
        return result;
    }
}
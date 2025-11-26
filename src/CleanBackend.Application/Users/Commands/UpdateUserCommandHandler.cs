using CleanBackend.Application.Users.Services;
using MediatR;

namespace CleanBackend.Application.Users.Commands;

public class UpdateUserCommandHandler(IUserService service) : IRequestHandler<UpdateUserCommand, bool>
{
    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        return await service.UpdateUserAsync(request.Request);
    }
}
using CleanBackend.Application.Users.Services;
using MediatR;

namespace CleanBackend.Application.Users.Commands.DeleteUser;

public class DeleteUserCommandHandler(IUserService service) : IRequestHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        return await service.DeleteUserAsync(request.Id);
    }
}
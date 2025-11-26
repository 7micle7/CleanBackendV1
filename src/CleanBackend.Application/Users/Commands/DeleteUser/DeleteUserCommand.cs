using MediatR;

namespace CleanBackend.Application.Users.Commands.DeleteUser;

public record DeleteUserCommand(int Id) : IRequest<bool>;

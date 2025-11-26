using CleanBackend.Application.Users.Dtos;
using MediatR;

namespace CleanBackend.Application.Users.Commands;

public class UpdateUserCommand(UpdateUserRequest request) : IRequest<bool>
{
    public UpdateUserRequest Request { get; } = request;
}
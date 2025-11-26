using CleanBackend.Application.Users.Dtos;
using MediatR;

namespace CleanBackend.Application.Users.Commands.CreateUser;

public class CreateUserCommand(CreateUserRequest request) : IRequest<int>
{
    public CreateUserRequest Request { get; } = request;
}
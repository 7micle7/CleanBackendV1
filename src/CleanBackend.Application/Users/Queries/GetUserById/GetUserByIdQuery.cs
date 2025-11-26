using CleanBackend.Application.Users.Dtos;
using MediatR;

namespace CleanBackend.Application.Users.Queries.GetUserById;

public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;
using CleanBackend.Application.Common.Pagination;
using CleanBackend.Application.Users.Dtos;
using MediatR;

namespace CleanBackend.Application.Users.Queries.GetAllUsers;

public record GetUsersQuery(int Page = 1, int PageSize = 10, string? Search = null ) : IRequest<PagedResult<UserDto>>;
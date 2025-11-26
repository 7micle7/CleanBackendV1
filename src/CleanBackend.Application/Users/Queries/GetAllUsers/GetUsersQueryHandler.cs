using AutoMapper;
using CleanBackend.Application.Common.Pagination;
using CleanBackend.Application.Interfaces;
using CleanBackend.Application.Users.Dtos;
using MediatR;

namespace CleanBackend.Application.Users.Queries.GetAllUsers;

public class GetUsersQueryHandler(IUserRepository repo, IMapper mapper)
    : IRequestHandler<GetUsersQuery, PagedResult<UserDto>>
{
    public async Task<PagedResult<UserDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var (items, total) = await repo.GetPagedAsync(request.Page, request.PageSize, request.Search);

        return new PagedResult<UserDto>
        {
            Items = mapper.Map<IReadOnlyList<UserDto>>(items),
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
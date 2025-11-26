using CleanBackend.Application.Common.Pagination;
using CleanBackend.Domain.Entities;

namespace CleanBackend.Application.Interfaces;

public interface IUserRepository: IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<(IReadOnlyList<User>, int)> GetPagedAsync(int page, int pageSize, string? search);
}
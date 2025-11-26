using CleanBackend.Application.Common.Pagination;
using CleanBackend.Application.Interfaces;
using CleanBackend.Domain.Entities;
using CleanBackend.Infrastructure.Persistence;
using CleanBackend.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CleanBackend.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }
    
    public async Task<(IReadOnlyList<User>, int)> GetPagedAsync(int page, int pageSize, string? search)
    {
        IQueryable<User> query = context.Users;

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Surname.Contains(search) ||
                x.Email.Contains(search));
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }
}
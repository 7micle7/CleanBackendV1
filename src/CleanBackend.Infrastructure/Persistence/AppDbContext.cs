using CleanBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanBackend.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
}
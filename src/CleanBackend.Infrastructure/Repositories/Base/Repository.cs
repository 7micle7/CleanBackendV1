using System.Linq.Expressions;
using CleanBackend.Application.Interfaces;
using CleanBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanBackend.Infrastructure.Repositories.Base;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(int id)
    {
        var result = await _dbSet.FindAsync(id);
        
        return result;
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        var result = await _dbSet.ToListAsync();
        
        return result;
    }
    
    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        
        return entity;
    }

    public async Task UpdateAsync(TEntity entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TEntity entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
    {
        var result = await _dbSet.Where(predicate).ToListAsync();

        return result;
    }
}
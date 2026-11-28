using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories;

public class GenericRepository<T> where T : BaseEntity
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _entities;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _entities = context.Set<T>();
    }

    public IQueryable<T> Query() => _entities.AsNoTracking();

    public async Task<T?> GetByIdAsync(int id) => await _entities.FindAsync(id);

    public async Task AddAsync(T entity)
    {
        _entities.Add(entity);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync() => _context.SaveChangesAsync();

    public async Task DeleteAsync(T entity)
    {
        _entities.Remove(entity);
        await _context.SaveChangesAsync();
    }
}

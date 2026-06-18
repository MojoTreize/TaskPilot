using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Taskflow.App.Data;

namespace Taskflow.App.Services;

/// <summary>
/// Generic repository over an entity type. Creates a fresh DbContext per call to keep
/// change tracking simple in a desktop scenario.
/// </summary>
public class Repository<T> where T : class
{
    /// <summary>Returns all entities, optionally filtered by a predicate.</summary>
    public async Task<List<T>> GetAllAsync()
    {
        await using var db = new AppDbContext();
        return await db.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        await using var db = new AppDbContext();
        return await db.Set<T>().FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await using var db = new AppDbContext();
        db.Set<T>().Add(entity);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        await using var db = new AppDbContext();
        db.Set<T>().Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        await using var db = new AppDbContext();
        db.Set<T>().Remove(entity);
        await db.SaveChangesAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;

namespace ProjetoGS.ApiService.Repositories;

/// <summary>Implementação genérica do Repository sobre o EF Core.</summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Db;
    protected readonly DbSet<T> Set;

    public Repository(AppDbContext db)
    {
        Db = db;
        Set = db.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync() => await Set.ToListAsync();

    public virtual async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);

    public virtual async Task<T> AddAsync(T entity)
    {
        await Set.AddAsync(entity);
        await Db.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        Set.Update(entity);
        await Db.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        Set.Remove(entity);
        await Db.SaveChangesAsync();
    }
}

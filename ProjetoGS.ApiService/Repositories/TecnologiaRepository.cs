using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories;

public class TecnologiaRepository : Repository<Tecnologia>, ITecnologiaRepository
{
    public TecnologiaRepository(AppDbContext db) : base(db) { }

    public async Task<IEnumerable<Tecnologia>> GetAllWithCategoriaAsync() =>
        await Set.Include(t => t.CategoriaImpacto)
                 .OrderByDescending(t => t.CriadoEm)
                 .ToListAsync();

    public async Task<Tecnologia?> GetByIdWithCategoriaAsync(int id) =>
        await Set.Include(t => t.CategoriaImpacto)
                 .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Dictionary<string, int>> CountByCategoriaAsync() =>
        await Set.Include(t => t.CategoriaImpacto)
                 .GroupBy(t => t.CategoriaImpacto!.Nome)
                 .Select(g => new { g.Key, Total = g.Count() })
                 .ToDictionaryAsync(x => x.Key, x => x.Total);

    public async Task<int> CountMissoesDistintasAsync() =>
        await Set.Select(t => t.MissaoOrigem).Distinct().CountAsync();

    public async Task<IEnumerable<Tecnologia>> GetUltimasAsync(int quantidade) =>
        await Set.Include(t => t.CategoriaImpacto)
                 .OrderByDescending(t => t.CriadoEm)
                 .Take(quantidade)
                 .ToListAsync();
}

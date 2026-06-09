using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories;

public interface ITecnologiaRepository : IRepository<Tecnologia>
{
    /// <summary>Lista tecnologias já incluindo a categoria de impacto.</summary>
    Task<IEnumerable<Tecnologia>> GetAllWithCategoriaAsync();

    Task<Tecnologia?> GetByIdWithCategoriaAsync(int id);

    /// <summary>Total de tecnologias por setor beneficiado (para gráficos do dashboard).</summary>
    Task<Dictionary<string, int>> CountByCategoriaAsync();

    Task<int> CountMissoesDistintasAsync();

    Task<IEnumerable<Tecnologia>> GetUltimasAsync(int quantidade);
}

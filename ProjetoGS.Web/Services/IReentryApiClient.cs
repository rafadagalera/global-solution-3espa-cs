using ProjetoGS.Web.Models;

namespace ProjetoGS.Web.Services;

/// <summary>Abstração do consumo da API (HttpClient). A Web nunca acessa o banco direto.</summary>
public interface IReentryApiClient
{
    Task<UsuarioDto?> LoginAsync(string email, string senha);
    Task<(bool ok, string? erro)> RegisterAsync(RegisterViewModel model);

    Task<StatsDto?> GetStatsAsync();

    Task<List<TecnologiaDto>> GetTecnologiasAsync();
    Task<TecnologiaDto?> GetTecnologiaAsync(int id);
    Task<bool> CriarTecnologiaAsync(TecnologiaForm form);
    Task<bool> AtualizarTecnologiaAsync(int id, TecnologiaForm form);
    Task<bool> ExcluirTecnologiaAsync(int id);

    Task<List<CategoriaDto>> GetCategoriasAsync();
}

using System.Net;
using System.Net.Http.Json;
using ProjetoGS.Web.Models;

namespace ProjetoGS.Web.Services;

public class ReentryApiClient : IReentryApiClient
{
    private readonly HttpClient _http;

    public ReentryApiClient(HttpClient http) => _http = http;

    // ----- Autenticação -----
    public async Task<UsuarioDto?> LoginAsync(string email, string senha)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/login", new { email, senha });
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<UsuarioDto>();
    }

    public async Task<(bool ok, string? erro)> RegisterAsync(RegisterViewModel model)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/register", new
        {
            nome = model.Nome,
            email = model.Email,
            senha = model.Senha,
            perfil = model.Perfil
        });

        if (resp.IsSuccessStatusCode) return (true, null);
        if (resp.StatusCode == HttpStatusCode.Conflict)
            return (false, "E-mail já cadastrado.");
        return (false, "Não foi possível concluir o cadastro.");
    }

    // ----- Dashboard -----
    public async Task<StatsDto?> GetStatsAsync() =>
        await _http.GetFromJsonAsync<StatsDto>("api/tecnologias/stats");

    // ----- Tecnologias (CRUD) -----
    public async Task<List<TecnologiaDto>> GetTecnologiasAsync() =>
        await _http.GetFromJsonAsync<List<TecnologiaDto>>("api/tecnologias") ?? new();

    public async Task<TecnologiaDto?> GetTecnologiaAsync(int id)
    {
        var resp = await _http.GetAsync($"api/tecnologias/{id}");
        return resp.IsSuccessStatusCode
            ? await resp.Content.ReadFromJsonAsync<TecnologiaDto>()
            : null;
    }

    public async Task<bool> CriarTecnologiaAsync(TecnologiaForm form)
    {
        var resp = await _http.PostAsJsonAsync("api/tecnologias", ToPayload(form));
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> AtualizarTecnologiaAsync(int id, TecnologiaForm form)
    {
        var resp = await _http.PutAsJsonAsync($"api/tecnologias/{id}", ToPayload(form));
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> ExcluirTecnologiaAsync(int id)
    {
        var resp = await _http.DeleteAsync($"api/tecnologias/{id}");
        return resp.IsSuccessStatusCode;
    }

    public async Task<List<CategoriaDto>> GetCategoriasAsync() =>
        await _http.GetFromJsonAsync<List<CategoriaDto>>("api/categorias") ?? new();

    private static object ToPayload(TecnologiaForm f) => new
    {
        nome = f.Nome,
        descricao = f.Descricao,
        missaoOrigem = f.MissaoOrigem,
        anoReentrada = f.AnoReentrada,
        nivelMaturidade = f.NivelMaturidade,
        categoriaImpactoId = f.CategoriaImpactoId
    };
}

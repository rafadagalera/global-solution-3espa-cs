using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

[Authorize] // Dashboard exige usuário autenticado.
public class HomeController : Controller
{
    private readonly IReentryApiClient _api;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IReentryApiClient api, ILogger<HomeController> logger)
    {
        _api = api;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var stats = await _api.GetStatsAsync();
            return View(stats ?? EmptyStats());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao obter estatísticas da API.");
            TempData["Erro"] = "Não foi possível contatar a API neste momento.";
            return View(EmptyStats());
        }
    }

    private static StatsDto EmptyStats() =>
        new(0, 0, 0, new Dictionary<string, int>(), new List<TecnologiaDto>());

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

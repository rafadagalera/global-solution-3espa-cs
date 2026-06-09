using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetoGS.Web.Models;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

[Authorize] // Listagem/visualização: qualquer usuário autenticado.
public class TecnologiasController : Controller
{
    private readonly IReentryApiClient _api;

    public TecnologiasController(IReentryApiClient api) => _api = api;

    // Listagem com busca por nome.
    public async Task<IActionResult> Index(string? busca)
    {
        var itens = await _api.GetTecnologiasAsync();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            itens = itens
                .Where(t => t.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase)
                         || t.MissaoOrigem.Contains(busca, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        ViewBag.Busca = busca;
        return View(itens);
    }

    public async Task<IActionResult> Details(int id)
    {
        var t = await _api.GetTecnologiaAsync(id);
        return t is null ? NotFound() : View(t);
    }

    // Criação restrita ao Administrador (Pilar C — proteção por diretiva/role).
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PreencherCategorias();
        return View(new TecnologiaForm());
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TecnologiaForm form)
    {
        if (!ModelState.IsValid)
        {
            await PreencherCategorias();
            return View(form);
        }

        if (!await _api.CriarTecnologiaAsync(form))
        {
            ModelState.AddModelError(string.Empty, "Erro ao criar tecnologia na API.");
            await PreencherCategorias();
            return View(form);
        }

        TempData["Sucesso"] = "Tecnologia cadastrada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var t = await _api.GetTecnologiaAsync(id);
        if (t is null) return NotFound();

        await PreencherCategorias();
        return View(new TecnologiaForm
        {
            Id = t.Id,
            Nome = t.Nome,
            Descricao = t.Descricao,
            MissaoOrigem = t.MissaoOrigem,
            AnoReentrada = t.AnoReentrada,
            NivelMaturidade = t.NivelMaturidade,
            CategoriaImpactoId = t.CategoriaImpactoId
        });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TecnologiaForm form)
    {
        if (!ModelState.IsValid)
        {
            await PreencherCategorias();
            return View(form);
        }

        if (!await _api.AtualizarTecnologiaAsync(id, form))
        {
            ModelState.AddModelError(string.Empty, "Erro ao atualizar tecnologia.");
            await PreencherCategorias();
            return View(form);
        }

        TempData["Sucesso"] = "Tecnologia atualizada.";
        return RedirectToAction(nameof(Index));
    }

    // Exclusão restrita ao Administrador.
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _api.GetTecnologiaAsync(id);
        return t is null ? NotFound() : View(t);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _api.ExcluirTecnologiaAsync(id);
        TempData["Sucesso"] = "Tecnologia removida.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PreencherCategorias()
    {
        var categorias = await _api.GetCategoriasAsync();
        ViewBag.Categorias = new SelectList(categorias, nameof(CategoriaDto.Id), nameof(CategoriaDto.Nome));
    }
}

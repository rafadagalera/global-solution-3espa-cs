using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.Dtos;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/tecnologias")]
public class TecnologiasController : ControllerBase
{
    private readonly ITecnologiaRepository _tecnologias;
    private readonly IRepository<CategoriaImpacto> _categorias;

    public TecnologiasController(ITecnologiaRepository tecnologias, IRepository<CategoriaImpacto> categorias)
    {
        _tecnologias = tecnologias;
        _categorias = categorias;
    }

    private static TecnologiaResponse ToResponse(Tecnologia t) => new(
        t.Id, t.Nome, t.Descricao, t.MissaoOrigem, t.AnoReentrada, t.NivelMaturidade,
        t.CategoriaImpactoId, t.CategoriaImpacto?.Nome ?? "—", t.CriadoEm);

    // GET /api/tecnologias
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TecnologiaResponse>>> GetAll()
    {
        var itens = await _tecnologias.GetAllWithCategoriaAsync();
        return Ok(itens.Select(ToResponse));
    }

    // GET /api/tecnologias/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TecnologiaResponse>> GetById(int id)
    {
        var t = await _tecnologias.GetByIdWithCategoriaAsync(id);
        return t is null ? NotFound() : Ok(ToResponse(t));
    }

    // GET /api/tecnologias/stats  — painel visual
    [HttpGet("stats")]
    public async Task<ActionResult<StatsResponse>> GetStats()
    {
        var todas = (await _tecnologias.GetAllWithCategoriaAsync()).ToList();
        var porSetor = await _tecnologias.CountByCategoriaAsync();
        var missoes = await _tecnologias.CountMissoesDistintasAsync();
        var ultimos = (await _tecnologias.GetUltimasAsync(5)).Select(ToResponse);

        return Ok(new StatsResponse(
            TotalTecnologias: todas.Count,
            MissoesMapeadas: missoes,
            SetoresBeneficiados: porSetor.Count,
            TecnologiasPorSetor: porSetor,
            UltimosCadastros: ultimos));
    }

    // POST /api/tecnologias
    [HttpPost]
    public async Task<ActionResult<TecnologiaResponse>> Create(TecnologiaRequest req)
    {
        if (await _categorias.GetByIdAsync(req.CategoriaImpactoId) is null)
            return BadRequest(new { mensagem = "Categoria de impacto inexistente." });

        var t = new Tecnologia
        {
            Nome = req.Nome,
            Descricao = req.Descricao,
            MissaoOrigem = req.MissaoOrigem,
            AnoReentrada = req.AnoReentrada,
            NivelMaturidade = req.NivelMaturidade,
            CategoriaImpactoId = req.CategoriaImpactoId
        };

        await _tecnologias.AddAsync(t);
        var criada = await _tecnologias.GetByIdWithCategoriaAsync(t.Id);
        return CreatedAtAction(nameof(GetById), new { id = t.Id }, ToResponse(criada!));
    }

    // PUT /api/tecnologias/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TecnologiaRequest req)
    {
        var t = await _tecnologias.GetByIdAsync(id);
        if (t is null) return NotFound();

        if (await _categorias.GetByIdAsync(req.CategoriaImpactoId) is null)
            return BadRequest(new { mensagem = "Categoria de impacto inexistente." });

        t.Nome = req.Nome;
        t.Descricao = req.Descricao;
        t.MissaoOrigem = req.MissaoOrigem;
        t.AnoReentrada = req.AnoReentrada;
        t.NivelMaturidade = req.NivelMaturidade;
        t.CategoriaImpactoId = req.CategoriaImpactoId;

        await _tecnologias.UpdateAsync(t);
        return NoContent();
    }

    // DELETE /api/tecnologias/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _tecnologias.GetByIdAsync(id);
        if (t is null) return NotFound();

        await _tecnologias.DeleteAsync(t);
        return NoContent();
    }
}

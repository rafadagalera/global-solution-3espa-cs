using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.Dtos;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly IRepository<CategoriaImpacto> _categorias;

    public CategoriasController(IRepository<CategoriaImpacto> categorias) => _categorias = categorias;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponse>>> GetAll()
    {
        var itens = await _categorias.GetAllAsync();
        return Ok(itens.Select(c => new CategoriaResponse(c.Id, c.Nome, c.Descricao)));
    }
}

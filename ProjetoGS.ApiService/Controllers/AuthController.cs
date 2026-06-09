using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.Dtos;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private static readonly string[] PerfisValidos = ["Pesquisador", "Administrador"];
    private readonly IUsuarioRepository _usuarios;

    public AuthController(IUsuarioRepository usuarios) => _usuarios = usuarios;

    /// <summary>Cadastra um usuário. A senha é armazenada apenas como hash BCrypt.</summary>
    [HttpPost("register")]
    public async Task<ActionResult<UsuarioResponse>> Register(RegisterRequest req)
    {
        if (await _usuarios.EmailExisteAsync(req.Email))
            return Conflict(new { mensagem = "E-mail já cadastrado." });

        var perfil = PerfisValidos.Contains(req.Perfil) ? req.Perfil : "Pesquisador";

        var usuario = new Usuario
        {
            Nome = req.Nome,
            Email = req.Email,
            Perfil = perfil,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(req.Senha)
        };

        await _usuarios.AddAsync(usuario);
        return CreatedAtAction(nameof(Register),
            new UsuarioResponse(usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil));
    }

    /// <summary>Valida credenciais com BCrypt e devolve o perfil para a Web montar os Claims.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<UsuarioResponse>> Login(LoginRequest req)
    {
        var usuario = await _usuarios.GetByEmailAsync(req.Email);
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(req.Senha, usuario.SenhaHash))
            return Unauthorized(new { mensagem = "Credenciais inválidas." });

        return Ok(new UsuarioResponse(usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil));
    }
}

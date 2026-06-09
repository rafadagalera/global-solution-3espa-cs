using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.ApiService.Dtos;

public class RegisterRequest
{
    [Required, MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Senha { get; set; } = string.Empty;

    /// <summary>"Pesquisador" (padrão) ou "Administrador".</summary>
    public string Perfil { get; set; } = "Pesquisador";
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;
}

/// <summary>Resposta de autenticação consumida pela Web para montar os Claims.</summary>
public record UsuarioResponse(int Id, string Nome, string Email, string Perfil);

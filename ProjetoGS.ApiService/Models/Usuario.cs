using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.ApiService.Models;

/// <summary>
/// Usuário da plataforma. A senha NUNCA é armazenada em texto plano — apenas o hash BCrypt.
/// </summary>
public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Hash BCrypt da senha. Requisito: nenhuma senha em texto plano.</summary>
    [Required]
    public string SenhaHash { get; set; } = string.Empty;

    /// <summary>Perfil de acesso: "Pesquisador" ou "Administrador" (injetado via Claims na Web).</summary>
    [Required]
    [MaxLength(20)]
    public string Perfil { get; set; } = "Pesquisador";

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

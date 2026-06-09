using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.Web.Models;

// Espelhos dos contratos expostos pela API (consumidos via HttpClient).

public record TecnologiaDto(
    int Id,
    string Nome,
    string Descricao,
    string MissaoOrigem,
    int AnoReentrada,
    int NivelMaturidade,
    int CategoriaImpactoId,
    string CategoriaNome,
    DateTime CriadoEm);

public record CategoriaDto(int Id, string Nome, string? Descricao);

public record StatsDto(
    int TotalTecnologias,
    int MissoesMapeadas,
    int SetoresBeneficiados,
    Dictionary<string, int> TecnologiasPorSetor,
    List<TecnologiaDto> UltimosCadastros);

public record UsuarioDto(int Id, string Nome, string Email, string Perfil);

// Payloads enviados para a API.
public class TecnologiaForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [Display(Name = "Nome da tecnologia")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a descrição.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a missão de origem.")]
    [Display(Name = "Missão de origem")]
    public string MissaoOrigem { get; set; } = string.Empty;

    [Range(1957, 2100, ErrorMessage = "Ano inválido.")]
    [Display(Name = "Ano de reentrada")]
    public int AnoReentrada { get; set; } = 2000;

    [Range(1, 9, ErrorMessage = "TRL deve ser de 1 a 9.")]
    [Display(Name = "Nível de maturidade (TRL)")]
    public int NivelMaturidade { get; set; } = 9;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
    [Display(Name = "Setor de impacto")]
    public int CategoriaImpactoId { get; set; }
}

// ViewModels de autenticação.
public class LoginViewModel
{
    [Required, EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;
}

public class RegisterViewModel
{
    [Required]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6, ErrorMessage = "Mínimo de 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    [Display(Name = "Perfil")]
    public string Perfil { get; set; } = "Pesquisador";
}

using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.ApiService.Dtos;

public record TecnologiaResponse(
    int Id,
    string Nome,
    string Descricao,
    string MissaoOrigem,
    int AnoReentrada,
    int NivelMaturidade,
    int CategoriaImpactoId,
    string CategoriaNome,
    DateTime CriadoEm);

public class TecnologiaRequest
{
    [Required, MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Descricao { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string MissaoOrigem { get; set; } = string.Empty;

    [Range(1957, 2100)]
    public int AnoReentrada { get; set; }

    [Range(1, 9)]
    public int NivelMaturidade { get; set; } = 9;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria de impacto válida.")]
    public int CategoriaImpactoId { get; set; }
}

public record CategoriaResponse(int Id, string Nome, string? Descricao);

/// <summary>Estatísticas agregadas para o painel (/api/tecnologias/stats).</summary>
public record StatsResponse(
    int TotalTecnologias,
    int MissoesMapeadas,
    int SetoresBeneficiados,
    Dictionary<string, int> TecnologiasPorSetor,
    IEnumerable<TecnologiaResponse> UltimosCadastros);

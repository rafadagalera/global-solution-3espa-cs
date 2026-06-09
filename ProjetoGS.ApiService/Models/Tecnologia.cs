using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoGS.ApiService.Models;

/// <summary>
/// Tecnologia derivada da exploração espacial (spinoff) catalogada na plataforma Reentry.
/// </summary>
public class Tecnologia
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Missão / programa espacial de origem (ex.: Apollo, ISS, Mars Rover).</summary>
    [Required]
    [MaxLength(120)]
    public string MissaoOrigem { get; set; } = string.Empty;

    /// <summary>Ano em que a tecnologia "reentrou" no mercado terrestre.</summary>
    public int AnoReentrada { get; set; }

    /// <summary>Nível de maturidade tecnológica (TRL 1-9) — métrica usada nos cards.</summary>
    [Range(1, 9)]
    public int NivelMaturidade { get; set; } = 9;

    public int CategoriaImpactoId { get; set; }

    [ForeignKey(nameof(CategoriaImpactoId))]
    public CategoriaImpacto? CategoriaImpacto { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

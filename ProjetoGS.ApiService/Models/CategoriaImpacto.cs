using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.ApiService.Models;

/// <summary>
/// Setor da Terra beneficiado por uma tecnologia derivada do espaço.
/// Ex.: Saúde, Agricultura, Consumo, Energia, Transporte.
/// </summary>
public class CategoriaImpacto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Descricao { get; set; }

    public ICollection<Tecnologia> Tecnologias { get; set; } = new List<Tecnologia>();
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoGS.ApiService.Models;

public class Tecnologia
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [MaxLength(200)]
    public string MissaoOrigem { get; set; } = string.Empty;

    public int AnoDerivacao { get; set; }

    [MaxLength(100)]
    public string Agencia { get; set; } = string.Empty;

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(CategoriaImpacto))]
    public int CategoriaImpactoId { get; set; }
    public CategoriaImpacto CategoriaImpacto { get; set; } = null!;
}

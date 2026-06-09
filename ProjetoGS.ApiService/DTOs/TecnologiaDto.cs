using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.ApiService.DTOs;

public class TecnologiaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string MissaoOrigem { get; set; } = string.Empty;
    public int AnoDerivacao { get; set; }
    public string Agencia { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public int CategoriaImpactoId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
}

public class TecnologiaCreateDto
{
    [Required, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [MaxLength(200)]
    public string MissaoOrigem { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int AnoDerivacao { get; set; }

    [MaxLength(100)]
    public string Agencia { get; set; } = string.Empty;

    [Required]
    public int CategoriaImpactoId { get; set; }
}

public class StatsDto
{
    public int TotalTecnologias { get; set; }
    public int TotalMissoes { get; set; }
    public int TotalSetores { get; set; }
    public Dictionary<string, int> TecnologiasPorCategoria { get; set; } = [];
}

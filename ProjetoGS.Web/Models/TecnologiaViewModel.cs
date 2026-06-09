using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.Web.Models;

public class TecnologiaViewModel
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

public class TecnologiaFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Missão de origem é obrigatória")]
    [MaxLength(200)]
    public string MissaoOrigem { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "Ano inválido")]
    public int AnoDerivacao { get; set; } = DateTime.Now.Year;

    [MaxLength(100)]
    public string Agencia { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione uma categoria")]
    public int CategoriaImpactoId { get; set; }

    public List<CategoriaViewModel> Categorias { get; set; } = [];
}

public class CategoriaViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}

public class StatsViewModel
{
    public int TotalTecnologias { get; set; }
    public int TotalMissoes { get; set; }
    public int TotalSetores { get; set; }
    public Dictionary<string, int> TecnologiasPorCategoria { get; set; } = [];
}

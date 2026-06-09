using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.ApiService.Models;

public class CategoriaImpacto
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Descricao { get; set; } = string.Empty;

    public ICollection<Tecnologia> Tecnologias { get; set; } = [];
}

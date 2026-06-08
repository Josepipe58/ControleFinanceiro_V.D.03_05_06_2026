using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades.Subcategorias;

public abstract class SubcategoriaBase
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string NomeSubcategoria { get; set; } = string.Empty;

    [NotMapped]
    public string NomeCategoria { get; set; } = string.Empty;
}

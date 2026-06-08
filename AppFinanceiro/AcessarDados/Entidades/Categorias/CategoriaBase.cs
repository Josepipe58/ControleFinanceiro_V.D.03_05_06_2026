using System.ComponentModel.DataAnnotations;

namespace AppFinanceiro.AcessarDados.Entidades.Categorias;

public abstract class CategoriaBase
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string NomeCategoria { get; set; }
}

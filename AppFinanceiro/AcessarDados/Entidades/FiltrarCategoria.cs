using System.ComponentModel.DataAnnotations;

namespace AppFinanceiro.AcessarDados.Entidades;

public class FiltrarCategoria
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string NomeDoFiltro { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades;

public abstract class EntidadeBase
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string NomeCategoria { get; set; }

    [Required, StringLength(100)]
    public string NomeSubcategoria { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Valor { get; set; }

    [Required, StringLength(30)]
    public string Tipo { get; set; }

    public DateTime Data { get; set; } = DateTime.Now;
}

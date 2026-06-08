using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades;

public class Aposentadoria
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "date")]
    public DateTime Data { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal IndiceDoAumento { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal ValorDoAumento { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal AtualizarValor { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal ValorDoBeneficio { get; set; }
}

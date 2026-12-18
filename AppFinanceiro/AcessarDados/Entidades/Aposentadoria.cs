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
    public decimal IndiceAumento { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal ValorAumento { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal AtualizarValor { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal ValorBeneficio { get; set; }
}

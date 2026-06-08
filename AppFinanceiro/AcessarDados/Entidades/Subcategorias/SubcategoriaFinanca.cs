using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades.Subcategorias;

public class SubcategoriaFinanca : SubcategoriaBase
{
    [ForeignKey(nameof(CategoriaFinancaId))]
    public int CategoriaFinancaId { get; set; }
}

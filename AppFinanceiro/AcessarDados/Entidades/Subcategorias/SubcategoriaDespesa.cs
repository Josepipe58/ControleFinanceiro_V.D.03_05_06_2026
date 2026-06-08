using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades.Subcategorias;

public class SubcategoriaDespesa : SubcategoriaBase
{
    [ForeignKey(nameof(CategoriaDespesaId))]
    public int CategoriaDespesaId { get; set; }
}

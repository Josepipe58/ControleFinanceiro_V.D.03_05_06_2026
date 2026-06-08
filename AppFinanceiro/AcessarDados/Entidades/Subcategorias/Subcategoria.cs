using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades.Subcategorias;

public class Subcategoria : SubcategoriaBase
{
    [ForeignKey(nameof(CategoriaId))]
    public int CategoriaId { get; set; }

    [NotMapped]
    public int FiltrarCategoriaId { get; set; }

    [NotMapped]
    public string NomeDoFiltro { get; set; }
}

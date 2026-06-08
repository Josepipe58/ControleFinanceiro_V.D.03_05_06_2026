using System.ComponentModel.DataAnnotations.Schema;

namespace AppFinanceiro.AcessarDados.Entidades.Categorias;

public class Categoria : CategoriaBase
{
    [ForeignKey(nameof(FiltrarCategoriaId))]
    public int FiltrarCategoriaId { get; set; }

    [NotMapped]
    public string NomeDoFiltro { get; set; }

    public virtual FiltrarCategoria FiltrarCategoria { get; set; }
}

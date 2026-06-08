using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models.Subcategorias;

public class SubcategoriaDespesaModel : SubcategoriasBase
{
    private int _categoriaDespesaId;
    public int CategoriaDespesaId
    {
        get => _categoriaDespesaId;
        set
        {
            _categoriaDespesaId = value;
            OnPropertyChanged(nameof(CategoriaDespesaId));
        }
    }

    private ObservableCollection<SubcategoriaDespesa> _listaSubcategoriasDespesa;
    public ObservableCollection<SubcategoriaDespesa> ListaDeSubcategoriasDespesa
    {
        get => _listaSubcategoriasDespesa;
        set
        {
            if (_listaSubcategoriasDespesa != value)
            {
                _listaSubcategoriasDespesa = value;
                OnPropertyChanged(nameof(ListaDeSubcategoriasDespesa));
            }
        }
    }
}

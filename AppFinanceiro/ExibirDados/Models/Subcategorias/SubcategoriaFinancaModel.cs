using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models.Subcategorias;

public class SubcategoriaFinancaModel : SubcategoriasBase
{
    private int _categoriaFinancaId;
    public int CategoriaFinancaId
    {
        get => _categoriaFinancaId;
        set
        {
            _categoriaFinancaId = value;
            OnPropertyChanged(nameof(CategoriaFinancaId));
        }
    }

    private ObservableCollection<SubcategoriaFinanca> _listaSubcategoriasFinanca;
    public ObservableCollection<SubcategoriaFinanca> ListaDeSubcategoriasFinanca
    {
        get => _listaSubcategoriasFinanca;
        set
        {
            if (_listaSubcategoriasFinanca != value)
            {
                _listaSubcategoriasFinanca = value;
                OnPropertyChanged(nameof(ListaDeSubcategoriasFinanca));
            }
        }
    }
}

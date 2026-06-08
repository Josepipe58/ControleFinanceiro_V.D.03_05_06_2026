using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models.Subcategorias;

public class SubcategoriaModel : SubcategoriasBase
{
    private int _categoriaId;
    public int CategoriaId
    {
        get => _categoriaId;
        set
        {
            _categoriaId = value;
            OnPropertyChanged(nameof(CategoriaId));
        }
    }

    private string _nomeDoFiltro;
    public string NomeDoFiltro
    {
        get => _nomeDoFiltro;
        set
        {
            _nomeDoFiltro = value;
            OnPropertyChanged(nameof(NomeDoFiltro));
        }
    }

    private ObservableCollection<Subcategoria> _listaDeSubcategorias;
    public ObservableCollection<Subcategoria> ListaDeSubcategorias
    {
        get => _listaDeSubcategorias;
        set
        {
            if (_listaDeSubcategorias != value)
            {
                _listaDeSubcategorias = value;
                OnPropertyChanged(nameof(ListaDeSubcategorias));
            }
        }
    }
}

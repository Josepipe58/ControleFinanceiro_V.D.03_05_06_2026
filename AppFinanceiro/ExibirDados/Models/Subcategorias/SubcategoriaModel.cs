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

    private string _nomeFiltro;
    public string NomeFiltro
    {
        get => _nomeFiltro;
        set
        {
            _nomeFiltro = value;
            OnPropertyChanged(nameof(NomeFiltro));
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

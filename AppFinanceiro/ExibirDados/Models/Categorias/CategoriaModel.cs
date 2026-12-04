using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Categorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models.Categorias;

public class CategoriaModel : CategoriasBase
{
    private int _filtrarCategoriaId;
    public int FiltrarCategoriaId
    {
        get => _filtrarCategoriaId;
        set
        {
            _filtrarCategoriaId = value;
            OnPropertyChanged(nameof(FiltrarCategoriaId));
        }
    }

    //Essa propriedade é usada como objeto de transferência ou variável.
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

    private ObservableCollection<FiltrarCategoria> _listaDeFiltrarCategoris;
    public ObservableCollection<FiltrarCategoria> ListaDeFiltrarCategorias
    {
        get => _listaDeFiltrarCategoris;
        set
        {
            if (_listaDeFiltrarCategoris != value)
            {
                _listaDeFiltrarCategoris = value;
                OnPropertyChanged(nameof(ListaDeFiltrarCategorias));
            }
        }
    }

    private ObservableCollection<Categoria> _listaDeCategorias;
    public ObservableCollection<Categoria> ListaDeCategorias
    {
        get => _listaDeCategorias;
        set
        {
            if (_listaDeCategorias != value)
            {
                _listaDeCategorias = value;
                OnPropertyChanged(nameof(ListaDeCategorias));
            }
        }
    }
}

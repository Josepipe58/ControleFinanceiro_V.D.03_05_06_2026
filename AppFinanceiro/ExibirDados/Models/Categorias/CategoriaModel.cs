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

    //Essa propriedade é usada para armazenar o índice selecionado
    //no ComboBox de Categorias na views de Subcategoria.
    private int _indiceSelecionadoCategoria;
    public int IndiceSelecionadoCategoria
    {
        get => _indiceSelecionadoCategoria;
        set
        {
            if (_indiceSelecionadoCategoria != value)
            {
                _indiceSelecionadoCategoria = value;
                OnPropertyChanged(nameof(IndiceSelecionadoCategoria));
            }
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

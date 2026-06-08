using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Categorias;

public partial class CategoriaViewModel : ViewModelBase
{
    public FiltrarCategoriaRepositorio _filtrarCategoriaRepositorio = new();

    public CategoriaModel CategoriaModel { get; set; } = new();

    private FiltrarCategoria _filtroSelecionado;
    public FiltrarCategoria FiltrarCategoriaSelecionada
    {
        get => _filtroSelecionado;
        set
        {
            if (_filtroSelecionado != value)
            {
                _filtroSelecionado = value;
                OnPropertyChanged(nameof(FiltrarCategoriaSelecionada));
                ObterListaDeCategorias();
            }
        }
    }

    public CategoriaViewModel()
    {
        //Carregar ComboBox de Filtrar Categorias
        CategoriaModel.ListaDeFiltrarCategorias = [];
        CategoriaModel.ListaDeFiltrarCategorias = _filtrarCategoriaRepositorio.ObterListaDeTodos();

        //Carregar DataGrid de Categorias.
        CategoriaModel.ListaDeCategorias = [];
        CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias().Where(x => x.FiltrarCategoriaId == 1)];
    }

    private void ObterListaDeCategorias()
    {
        if (FiltrarCategoriaSelecionada != null)
        {
            CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias()
                .Where(x => x.NomeDoFiltro == FiltrarCategoriaSelecionada.NomeDoFiltro)];

        }
        else
        {
            CategoriaModel.ListaDeCategorias = [];
        }
    }

    public void LimparDados()
    {

        CategoriaModel.Id = 0;
        CategoriaModel.NomeCategoria = null;

        //Carregar DataGrid de Categorias.
        CategoriaModel.ListaDeCategorias = [];
        CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias()
            .Where(x => x.NomeDoFiltro == CategoriaModel.NomeDoFiltro)];
    }
}

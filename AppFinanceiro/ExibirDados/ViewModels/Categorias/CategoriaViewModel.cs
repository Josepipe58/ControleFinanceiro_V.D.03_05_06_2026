using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados;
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
        try
        {
            //Carregar ComboBox de Filtrar Categorias
            CategoriaModel.ListaDeFiltrarCategorias = [];
            CategoriaModel.ListaDeFiltrarCategorias = _filtrarCategoriaRepositorio.ObterListaDeTodos();

            //Carregar DataGrid de Categorias.
            CategoriaModel.ListaDeCategorias = [];
            CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias().Where(x => x.FiltrarCategoriaId == 1)];

            //Seleciona o primeiro filtro disponível para carregar as categorias.
            var filtroPadrao = CategoriaModel.ListaDeFiltrarCategorias.FirstOrDefault();
            if (filtroPadrao != null)
            {
                CategoriaModel.FiltrarCategoriaId = filtroPadrao.Id;
                FiltrarCategoriaSelecionada = filtroPadrao;
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    private void ObterListaDeCategorias()
    {
        try
        {
            if (FiltrarCategoriaSelecionada != null)
            {
                CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias()
                    .Where(x => x.NomeFiltro == FiltrarCategoriaSelecionada.NomeFiltro)];
            }
            else
            {
                CategoriaModel.ListaDeCategorias = [];
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public void LimparDados()
    {
        try
        {
            CategoriaModel.Id = 0;
            CategoriaModel.NomeCategoria = null;

            //Carregar DataGrid de Categorias.
            CategoriaModel.ListaDeCategorias = [];
            CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias()
                .Where(x => x.NomeFiltro == CategoriaModel.NomeFiltro)];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

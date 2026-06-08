using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Subcategorias;

public partial class SubcategoriaViewModel : ViewModelBase
{
    public FiltrarCategoriaRepositorio _filtrarCategoriaRepositorio = new();
    public CategoriaRepositorio _categoriaRepositorio = new();

    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();

    private string _textoPesquisa;
    public string TextoPesquisa
    {
        get => _textoPesquisa;
        set
        {
            if (_textoPesquisa != value)
            {
                _textoPesquisa = value;
                OnPropertyChanged(nameof(TextoPesquisa));
                PesquisarEFiltrarSubcategorias();
            }
        }
    }

    //Propriedade do evento: "SelectionChanged" entre o ComboBox de Filtrar Categorias e o ComboBox de Categorias.
    private FiltrarCategoria _filtrarCategoriaSelecionada;
    public FiltrarCategoria FiltrarCategoriaSelecionada
    {
        get => _filtrarCategoriaSelecionada;
        set
        {
            if (_filtrarCategoriaSelecionada != value)
            {
                _filtrarCategoriaSelecionada = value;
                OnPropertyChanged(nameof(FiltrarCategoriaSelecionada));
                ObterListaDeCategorias();

            }
        }
    }

    public SubcategoriaViewModel()
    {
        TextoPesquisa = string.Empty;
        SubcategoriaModel.ListaDeSubcategorias = [];
        ObterListas();
    }

    // Método do evento: atualiza categorias e aplica filtro
    private void ObterListaDeCategorias()
    {
        if (FiltrarCategoriaSelecionada != null)
        {
            CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategoriasPorId(FiltrarCategoriaSelecionada.Id)];
            CategoriaModel.IndiceSelecionadoCategoria = 0;

            // Atualiza a listagem de subcategorias considerando o filtro e o texto da pesquisa.
            PesquisarEFiltrarSubcategorias();
        }
        else
        {
            CategoriaModel.ListaDeCategorias = [];
            PesquisarEFiltrarSubcategorias();
        }
    }

    // Centraliza a lógica de filtragem das Subcategorias (por Filtro selecionado e texto de busca)
    private void PesquisarEFiltrarSubcategorias()
    {
        var listaDeSubcategorias = SubcategoriaRepositorio.ObterSubcategorias() ?? Enumerable.Empty<Subcategoria>();

        // Aplica filtro por FiltrarCategoriaSelecionada (se existir)
        if (FiltrarCategoriaSelecionada != null)
        {
            listaDeSubcategorias = listaDeSubcategorias.Where(x => string.Equals(x.NomeDoFiltro, FiltrarCategoriaSelecionada.NomeDoFiltro,
                StringComparison.OrdinalIgnoreCase));
        }

        // Aplica filtro por texto de pesquisa (se informado)
        if (!string.IsNullOrWhiteSpace(TextoPesquisa))
        {
            var busca = TextoPesquisa.Trim();
            listaDeSubcategorias = listaDeSubcategorias.Where(sc => !string.IsNullOrEmpty(sc.NomeSubcategoria) &&
                                      sc.NomeSubcategoria.Contains(busca, StringComparison.OrdinalIgnoreCase));
        }
        SubcategoriaModel.ListaDeSubcategorias = [.. listaDeSubcategorias];
    }

    public void ObterListas()
    {
        try
        {
            //Carregar ComboBox de Filtrar Categorias.
            CategoriaModel.ListaDeFiltrarCategorias = [];
            CategoriaModel.ListaDeFiltrarCategorias = [.. _filtrarCategoriaRepositorio.ObterListaDeTodos()];

            //Carregar ComboBox de Categorias.
            CategoriaModel.ListaDeCategorias = [];
            CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategorias()];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }

    public void LimparDados()
    {
        SubcategoriaModel.Id = 0;
        SubcategoriaModel.NomeSubcategoria = null;
        SubcategoriaModel.ListaDeSubcategorias = [.. SubcategoriaRepositorio.ObterSubcategorias()
            .Where(x => x.NomeDoFiltro == SubcategoriaModel.NomeDoFiltro)];
    }
}

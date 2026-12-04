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

        //Seleciona o primeiro filtro disponível para carregar as categorias.
        FiltrarCategoriaSelecionada = CategoriaModel.ListaDeFiltrarCategorias.FirstOrDefault();
    }

    // Método do evento: atualiza categorias e aplica filtro
    private void ObterListaDeCategorias()
    {
        try
        {
            if (FiltrarCategoriaSelecionada != null)
            {
                CategoriaModel.ListaDeCategorias = [.. CategoriaRepositorio.ObterCategoriasPorId(FiltrarCategoriaSelecionada.Id)];

                //Seleciona a primeira categoria da nova lista, já que o índice fixo deixaria a seleção inválida.
                SubcategoriaModel.CategoriaId = CategoriaModel.ListaDeCategorias.FirstOrDefault()?.Id ?? 0;

                // Atualiza a listagem de subcategorias considerando o filtro e o texto da pesquisa.
                PesquisarEFiltrarSubcategorias();
            }
            else
            {
                CategoriaModel.ListaDeCategorias = [];
                PesquisarEFiltrarSubcategorias();
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    // Centraliza a lógica de filtragem das Subcategorias (por Filtro selecionado e texto de busca)
    private void PesquisarEFiltrarSubcategorias()
    {
        try
        {
            IEnumerable<Subcategoria> listaDeSubcategorias = SubcategoriaRepositorio.ObterSubcategorias();

            // Aplica filtro por FiltrarCategoriaSelecionada (se existir)
            if (FiltrarCategoriaSelecionada != null)
            {
                listaDeSubcategorias = listaDeSubcategorias.Where(x => string.Equals(x.NomeFiltro, FiltrarCategoriaSelecionada.NomeFiltro,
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
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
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
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return;
        }
    }

    public void LimparDados()
    {
        try
        {
            SubcategoriaModel.Id = 0;
            SubcategoriaModel.NomeSubcategoria = null;
            SubcategoriaModel.ListaDeSubcategorias = [.. SubcategoriaRepositorio.ObterSubcategorias()
                .Where(x => x.NomeFiltro == SubcategoriaModel.NomeFiltro)];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

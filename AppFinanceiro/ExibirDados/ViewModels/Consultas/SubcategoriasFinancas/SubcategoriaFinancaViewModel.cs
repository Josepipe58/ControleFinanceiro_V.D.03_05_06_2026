using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.SubcategoriasFinancas;

public partial class SubcategoriaFinancaViewModel : ViewModelBase
{
    public CategoriaFinancaRepositorio _categoriaFinancaRepositorio = new();

    public CategoriaFinancaModel CategoriaFinancaModel { get; set; } = new();
    public SubcategoriaFinancaModel SubcategoriaFinancaModel { get; set; } = new();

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
                PesquuisarSubcategorias();
            }
        }
    }

    public SubcategoriaFinancaViewModel()
    {
        TextoPesquisa = string.Empty;
        ObterListass();
    }

    // Centraliza a lógica de filtragem das Subcategorias (por Filtro selecionado e texto de busca).
    private void PesquuisarSubcategorias()
    {
        try
        {
            IEnumerable<SubcategoriaFinanca> listaSubcategoriasFinancas = SubcategoriaFinancaRepositorio.ObterSubcategoriasFinanca();

            // Aplica filtro por texto de pesquisa (se informado).
            if (!string.IsNullOrWhiteSpace(TextoPesquisa))
            {
                var busca = TextoPesquisa.Trim();
                listaSubcategoriasFinancas = listaSubcategoriasFinancas.Where(sc => !string.IsNullOrEmpty(sc.NomeSubcategoria)
                && sc.NomeSubcategoria.Contains(busca, StringComparison.OrdinalIgnoreCase));
            }
            SubcategoriaFinancaModel.ListaDeSubcategoriasFinanca = [.. listaSubcategoriasFinancas];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    private void ObterListass()
    {
        try
        {
            //Carregar ComboBox de Categorias de Finança.
            CategoriaFinancaModel.ListaDeCategoriasFinanca = [.. _categoriaFinancaRepositorio.ObterListaDeTodos()];

            //Seleciona a primeira categoria disponível como padrão.
            SubcategoriaFinancaModel.CategoriaFinancaId =
                CategoriaFinancaModel.ListaDeCategoriasFinanca.FirstOrDefault()?.Id ?? 0;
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
            SubcategoriaFinancaModel.Id = 0;
            SubcategoriaFinancaModel.NomeSubcategoria = null;
            SubcategoriaFinancaModel.ListaDeSubcategoriasFinanca = [.. SubcategoriaFinancaRepositorio.ObterSubcategoriasFinanca()];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

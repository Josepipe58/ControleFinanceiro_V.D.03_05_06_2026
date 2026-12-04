using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.SubcategoriasDespesas;

public partial class SubcategoriaDespesaViewModel : ViewModelBase
{
    public CategoriaDespesaRepositorio _categoriaDespesaRepositorio = new();

    public CategoriaDespesaModel CategoriaDespesaModel { get; set; } = new();
    public SubcategoriaDespesaModel SubcategoriaDespesaModel { get; set; } = new();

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

    public SubcategoriaDespesaViewModel()
    {
        TextoPesquisa = string.Empty;
        ObterListas();
    }

    public void ObterListas()
    {
        try
        {
            //Carregar ComboBox de Categorias de Despesa.
            CategoriaDespesaModel.ListaDeCategoriasDespesa = [.. _categoriaDespesaRepositorio.ObterListaDeTodos()];

            //Seleciona a primeira categoria disponível como padrão.
            SubcategoriaDespesaModel.CategoriaDespesaId =
                CategoriaDespesaModel.ListaDeCategoriasDespesa.FirstOrDefault()?.Id ?? 0;
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return;
        }
    }

    // Centraliza a lógica de filtragem das Subcategorias (por Filtro selecionado e texto de busca).
    private void PesquuisarSubcategorias()
    {
        try
        {
            IEnumerable<SubcategoriaDespesa> listaSubcategoriasDespesa = SubcategoriaDespesaRepositorio.ObterSubcategoriasDespesa();

            // Aplica filtro por texto de pesquisa (se informado).
            if (!string.IsNullOrWhiteSpace(TextoPesquisa))
            {
                var busca = TextoPesquisa.Trim();
                listaSubcategoriasDespesa = listaSubcategoriasDespesa.Where(sc => !string.IsNullOrEmpty(sc.NomeSubcategoria)
                && sc.NomeSubcategoria.Contains(busca, StringComparison.OrdinalIgnoreCase));
            }
            SubcategoriaDespesaModel.ListaDeSubcategoriasDespesa = [.. listaSubcategoriasDespesa];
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
            SubcategoriaDespesaModel.Id = 0;
            SubcategoriaDespesaModel.NomeSubcategoria = null;
            SubcategoriaDespesaModel.ListaDeSubcategoriasDespesa = [.. SubcategoriaDespesaRepositorio.ObterSubcategoriasDespesa()];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

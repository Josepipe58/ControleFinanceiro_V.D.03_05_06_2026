using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.CategoriasDespesas;

public partial class CategoriaDespesaViewModel
{
    public CategoriaDespesaRepositorio _categoriaDespesaRepositorio = new();

    public CategoriaDespesaModel CategoriaDespesaModel { get; set; } = new();

    public CategoriaDespesaViewModel()
    {
        try
        {
            //Carregar DataGrid de Categorias de Despesa.
            CategoriaDespesaModel.ListaDeCategoriasDespesa = [];
            CategoriaDespesaModel.ListaDeCategoriasDespesa = _categoriaDespesaRepositorio.ObterListaDeTodos();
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
            CategoriaDespesaModel.Id = 0;
            CategoriaDespesaModel.NomeCategoria = null;
            CategoriaDespesaModel.ListaDeCategoriasDespesa = _categoriaDespesaRepositorio.ObterListaDeTodos();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

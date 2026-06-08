using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.CategoriasDespesas;

public partial class CategoriaDespesaViewModel
{
    public CategoriaDespesaRepositorio _categoriaDespesaRepositorio = new();

    public CategoriaDespesaModel CategoriaDespesaModel { get; set; } = new();

    public CategoriaDespesaViewModel()
    {
        //Carregar DataGrid de Categorias de Despesa.
        CategoriaDespesaModel.ListaDeCategoriasDespesa = [];
        CategoriaDespesaModel.ListaDeCategoriasDespesa = _categoriaDespesaRepositorio.ObterListaDeTodos();
    }

    public void LimparDados()
    {
        CategoriaDespesaModel.Id = 0;
        CategoriaDespesaModel.NomeCategoria = null;
        CategoriaDespesaModel.ListaDeCategoriasDespesa = _categoriaDespesaRepositorio.ObterListaDeTodos();
    }
}

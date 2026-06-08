using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.CategoriasFinancas;

public partial class CategoriaFinancaViewModel
{
    public CategoriaFinancaRepositorio _categoriaFinancaRepositorio = new();

    public CategoriaFinancaModel CategoriaFinancaModel { get; set; } = new();

    public CategoriaFinancaViewModel()
    {
        //Carregar DataGrid de Categorias de Finança.
        CategoriaFinancaModel.ListaDeCategoriasFinanca = [];
        CategoriaFinancaModel.ListaDeCategoriasFinanca = _categoriaFinancaRepositorio.ObterListaDeTodos();
    }

    public void LimparDados()
    {
        CategoriaFinancaModel.Id = 0;
        CategoriaFinancaModel.NomeCategoria = null;
        CategoriaFinancaModel.ListaDeCategoriasFinanca = _categoriaFinancaRepositorio.ObterListaDeTodos();
    }
}

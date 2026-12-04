using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.CategoriasFinancas;

public partial class CategoriaFinancaViewModel
{
    public CategoriaFinancaRepositorio _categoriaFinancaRepositorio = new();

    public CategoriaFinancaModel CategoriaFinancaModel { get; set; } = new();

    public CategoriaFinancaViewModel()
    {
        try
        {
            //Carregar DataGrid de Categorias de Finança.
            CategoriaFinancaModel.ListaDeCategoriasFinanca = [];
            CategoriaFinancaModel.ListaDeCategoriasFinanca = _categoriaFinancaRepositorio.ObterListaDeTodos();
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
            CategoriaFinancaModel.Id = 0;
            CategoriaFinancaModel.NomeCategoria = null;
            CategoriaFinancaModel.ListaDeCategoriasFinanca = _categoriaFinancaRepositorio.ObterListaDeTodos();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

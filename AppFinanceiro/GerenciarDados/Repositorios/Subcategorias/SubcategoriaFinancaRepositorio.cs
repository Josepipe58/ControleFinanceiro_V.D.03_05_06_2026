using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;

public class SubcategoriaFinancaRepositorio : Repositorio<SubcategoriaFinanca>
{
    public static ObservableCollection<SubcategoriaFinanca> ObterSubcategoriasFinanca()
    {
        try
        {
            using Contexto contexto = new();
            var listaDeSubcategoriasConsultarFinanca = contexto.TCategoriaFinanca
                .Join(contexto.TSubcategoriaFinanca,
                c => c.Id,
                sc => sc.CategoriaFinancaId,
                (c, sc) => new SubcategoriaFinanca
                {
                    Id = sc.Id,
                    NomeSubcategoria = sc.NomeSubcategoria,
                    CategoriaFinancaId = sc.CategoriaFinancaId,
                    NomeCategoria = c.NomeCategoria,
                }).OrderByDescending(sc => sc.Id);

            return [.. listaDeSubcategoriasConsultarFinanca];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSubcategoriasConsultarFinanca";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);

            return [];
        }
    }

    public static ObservableCollection<SubcategoriaFinanca> ObterSubcategoriasFinancaPorId(int id)
    {
        try
        {
            using Contexto contexto = new();
            var listaDeSubcategoriasConsultarFinanca = contexto.TCategoriaFinanca
                .Join(contexto.TSubcategoriaFinanca,
                c => c.Id,
                sc => sc.CategoriaFinancaId,
                (c, sc) => new SubcategoriaFinanca
                {
                    Id = sc.Id,
                    NomeSubcategoria = sc.NomeSubcategoria,
                    CategoriaFinancaId = sc.CategoriaFinancaId,
                    NomeCategoria = c.NomeCategoria,
                }).Where(sc => sc.CategoriaFinancaId == id);

            return [.. listaDeSubcategoriasConsultarFinanca];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSubcategoriasFinancaPorId";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);

            return [];
        }
    }
}

using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;

public class SubcategoriaDespesaRepositorio : Repositorio<SubcategoriaDespesa>
{
    public static ObservableCollection<SubcategoriaDespesa> ObterSubcategoriasDespesa()
    {
        try
        {
            using Contexto contexto = new();
            var listaSubcategoriasDespesa = contexto.TCategoriaDespesa
                .Join(contexto.TSubcategoriaDespesa,
                c => c.Id,
                sc => sc.CategoriaDespesaId,
                (c, sc) => new SubcategoriaDespesa
                {
                    Id = sc.Id,
                    NomeSubcategoria = sc.NomeSubcategoria,
                    CategoriaDespesaId = sc.CategoriaDespesaId,
                    NomeCategoria = c.NomeCategoria,
                }).OrderByDescending(sc => sc.Id);

            return [.. listaSubcategoriasDespesa];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSubcategoriasDespesa";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);

            return [];
        }
    }

    public static ObservableCollection<SubcategoriaDespesa> ObterSubcategoriasDespesaPorId(int id)
    {
        try
        {
            using Contexto contexto = new();
            var listaSubcategoriasDespesa = contexto.TCategoriaDespesa
                .Join(contexto.TSubcategoriaDespesa,
                c => c.Id,
                sc => sc.CategoriaDespesaId,
                (c, sc) => new SubcategoriaDespesa
                {
                    Id = sc.Id,
                    NomeSubcategoria = sc.NomeSubcategoria,
                    CategoriaDespesaId = sc.CategoriaDespesaId,
                    NomeCategoria = c.NomeCategoria,
                }).Where(sc => sc.CategoriaDespesaId == id).OrderBy(sc => sc.NomeSubcategoria);

            return [.. listaSubcategoriasDespesa];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSubcategoriasDespesaPorId";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);

            return [];
        }
    }
}

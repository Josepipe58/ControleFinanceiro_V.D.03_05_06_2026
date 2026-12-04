using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;

public class SubcategoriaRepositorio : Repositorio<Subcategoria>
{
    public static ObservableCollection<Subcategoria> ObterSubcategorias()
    {
        using Contexto contexto = new();
        var listaDeSubcategorias = contexto.TCategoria.Join(contexto.TFiltrarCategoria,
            c => c.FiltrarCategoriaId,
            f => f.Id,
            (c, f) => new { c, f })
            .Join(contexto.TSubcategoria,
            cf => cf.c.Id,
            sc => sc.CategoriaId,
            (cf, sc) => new Subcategoria
            {
                Id = sc.Id,
                NomeSubcategoria = sc.NomeSubcategoria,
                CategoriaId = sc.CategoriaId,
                NomeCategoria = cf.c.NomeCategoria,
                FiltrarCategoriaId = cf.c.FiltrarCategoriaId,
                NomeFiltro = cf.f.NomeFiltro
            }).OrderByDescending(sc => sc.Id);

        return [.. listaDeSubcategorias];
    }

    public static ObservableCollection<Subcategoria> ObterSubcategoriasPorId(int id)
    {
        using Contexto contexto = new();
        var listaDeSubcategorias = contexto.TCategoria.Join(contexto.TFiltrarCategoria,
            c => c.FiltrarCategoriaId,
            f => f.Id,
            (c, f) => new { c, f })
            .Join(contexto.TSubcategoria,
            cf => cf.c.Id,
            sc => sc.CategoriaId,
            (cf, sc) => new Subcategoria
            {
                Id = sc.Id,
                NomeSubcategoria = sc.NomeSubcategoria,
                CategoriaId = sc.CategoriaId
            }).Where(sc => sc.CategoriaId == id)
            .OrderBy(sc => sc.NomeSubcategoria).ToList();

        return [.. listaDeSubcategorias];
    }
}

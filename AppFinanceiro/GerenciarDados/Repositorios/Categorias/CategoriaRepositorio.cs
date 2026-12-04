using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Categorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Categorias;

public class CategoriaRepositorio : Repositorio<Categoria>
{

    public static ObservableCollection<Categoria> ObterCategorias()
    {
        using Contexto contexto = new();
        ObservableCollection<Categoria> lCategorias = [.. contexto.TCategoria];
        ObservableCollection<FiltrarCategoria> lFiltrarCategorias = [.. contexto.TFiltrarCategoria];
        var listaDeCategorias = lCategorias.GroupJoin(lFiltrarCategorias,
            c => c.FiltrarCategoriaId,
            fc => fc.Id,
            (c, cfGrupo) => new Categoria
            {
                Id = c.Id,
                NomeCategoria = c.NomeCategoria,
                FiltrarCategoriaId = c.FiltrarCategoriaId,
                NomeFiltro = c.FiltrarCategoria.NomeFiltro

            }).OrderByDescending(c => c.Id);

        return [.. listaDeCategorias];
    }

    public static ObservableCollection<Categoria> ObterCategoriasPorId(int id)
    {
        ObservableCollection<Categoria> listaDeCategorias = [];
        using Contexto contexto = new();
        listaDeCategorias = [.. contexto.TCategoria
            .Where(c => c.FiltrarCategoriaId == id).OrderBy(c => c.NomeCategoria)];

        return listaDeCategorias;
    }
}

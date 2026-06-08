using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Categorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Categorias;

public class CategoriaRepositorio : Repositorio<Categoria>
{

    public static ObservableCollection<Categoria> ObterCategorias()
    {
        try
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
                    NomeDoFiltro = c.FiltrarCategoria.NomeDoFiltro

                }).OrderByDescending(c => c.Id);

            return [.. listaDeCategorias];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterCategorias";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);

            return [];
        }
    }

    public static ObservableCollection<Categoria> ObterCategoriasPorId(int id)
    {
        try
        {
            ObservableCollection<Categoria> listaDeCategorias = [];
            using Contexto contexto = new();
            listaDeCategorias = [.. contexto.TCategoria
                .Where(c => c.FiltrarCategoriaId == id).OrderBy(c => c.NomeCategoria)];

            return listaDeCategorias;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterCategoriasPorId";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}

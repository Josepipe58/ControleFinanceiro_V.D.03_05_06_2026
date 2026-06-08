using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class ReceitaRepositorio : Repositorio<Receita>
{
    public static ObservableCollection<Receita> ObterReceitaPorAno(int ano)
    {
        using Contexto contexto = new();
        var listaDeReceitas = contexto.TReceita.Select(x => new Receita()
        {
            Id = x.Id,
            NomeCategoria = x.NomeCategoria,
            NomeSubcategoria = x.NomeSubcategoria,
            Valor = x.Valor,
            Tipo = x.Tipo,
            Data = x.Data,
        }).Where(x => x.Data.Year == ano).OrderByDescending(x => x.Id).ToList();

        return [.. listaDeReceitas];
    }
}

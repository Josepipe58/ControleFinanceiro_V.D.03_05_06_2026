using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class InvestimentoRepositorio : Repositorio<Investimento>
{
    public static ObservableCollection<Investimento> ObterInvestimentoPorAno(int ano)
    {
        using Contexto contexto = new();
        var listaDeInvestimentos = contexto.TInvestimento.Select(x => new Investimento()
        {
            Id = x.Id,
            NomeCategoria = x.NomeCategoria,
            NomeSubcategoria = x.NomeSubcategoria,
            Valor = x.Valor,
            Tipo = x.Tipo,
            Data = x.Data,
        }).Where(x => x.Data.Year == ano).OrderByDescending(x => x.Id).ToList();

        return [.. listaDeInvestimentos];
    }
}

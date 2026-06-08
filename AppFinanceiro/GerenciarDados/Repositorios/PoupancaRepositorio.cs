using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class PoupancaRepositorio : Repositorio<Poupanca>
{
    public static ObservableCollection<Poupanca> ObterPoupancaPorAno(int ano)
    {
        using Contexto contexto = new();
        var listaDePoupanca = contexto.TPoupanca.Select(x => new Poupanca()
        {
            Id = x.Id,
            NomeCategoria = x.NomeCategoria,
            NomeSubcategoria = x.NomeSubcategoria,
            Valor = x.Valor,
            Tipo = x.Tipo,
            Data = x.Data,
        }).Where(x => x.Data.Year == ano).OrderByDescending(x => x.Id).ToList();

        return [.. listaDePoupanca];
    }
}

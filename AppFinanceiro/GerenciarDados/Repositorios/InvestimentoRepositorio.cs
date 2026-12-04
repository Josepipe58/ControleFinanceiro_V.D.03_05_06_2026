using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class InvestimentoRepositorio : Repositorio<Investimento>
{
    public static ObservableCollection<Investimento> ObterInvestimentoPorAno(int ano) => ObterPorAno(ano);
}

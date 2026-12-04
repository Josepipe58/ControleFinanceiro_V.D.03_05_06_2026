using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class PoupancaRepositorio : Repositorio<Poupanca>
{
    public static ObservableCollection<Poupanca> ObterPoupancaPorAno(int ano) => ObterPorAno(ano);
}

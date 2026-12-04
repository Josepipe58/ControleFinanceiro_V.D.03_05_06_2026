using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class DespesaRepositorio : Repositorio<Despesa>
{
    public static ObservableCollection<Despesa> ObterDespesaPorAno(int ano) => ObterPorAno(ano);
}

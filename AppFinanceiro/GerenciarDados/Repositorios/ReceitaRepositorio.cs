using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class ReceitaRepositorio : Repositorio<Receita>
{
    public static ObservableCollection<Receita> ObterReceitaPorAno(int ano) => ObterPorAno(ano);
}

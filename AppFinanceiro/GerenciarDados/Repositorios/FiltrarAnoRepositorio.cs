using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios;

public class FiltrarAnoRepositorio : Repositorio<FiltrarAno>
{
    public static ObservableCollection<FiltrarAno> ObterListaDeAnos()
    {

        DateTime dataAtual = DateTime.Now;
        int anoAtual = dataAtual.Year;
        using Contexto contexto = new();
        ObservableCollection<FiltrarAno> listaDeAnos = new(contexto.TFiltrarAno.Select(x => new FiltrarAno()
        {
            Id = x.Id,
            PesquisarAno = x.PesquisarAno,
        }).OrderBy(x => x.PesquisarAno).ToList());
        listaDeAnos.Insert(0, new FiltrarAno() { Id = 0, PesquisarAno = anoAtual });
        return listaDeAnos;
    }
}

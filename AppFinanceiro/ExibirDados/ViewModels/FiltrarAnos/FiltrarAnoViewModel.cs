using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.ViewModels.FiltrarAnos;

public partial class FiltrarAnoViewModel
{
    public FiltrarAnoRepositorio _anoRepositorio = new();

    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();

    public FiltrarAnoViewModel()
    {
        try
        {
            //Carregar DataGrid de Anos.
            FiltrarAnoModel.ListaDeAnos = [];
            FiltrarAnoModel.ListaDeAnos = _anoRepositorio.ObterListaDeTodos();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public void LimparDados()
    {
        try
        {
            FiltrarAnoModel.Id = 0;
            FiltrarAnoModel.PesquisarAno = 0;

            var listaDeAnos = _anoRepositorio.ObterListaDeTodos().ToList();
            FiltrarAnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<FiltrarAno>(listaDeAnos) : [];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
}

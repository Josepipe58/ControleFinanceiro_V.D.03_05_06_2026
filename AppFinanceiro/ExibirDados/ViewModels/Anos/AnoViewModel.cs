using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.ViewModels.Anos;

public partial class AnoViewModel
{
    public AnoRepositorio _anoRepositorio = new();

    public AnoModel AnoModel { get; set; } = new();

    public AnoViewModel()
    {
        //Carregar DataGrid de Anos.
        AnoModel.ListaDeAnos = [];
        AnoModel.ListaDeAnos = _anoRepositorio.ObterListaDeTodos();
    }

    public void LimparDados()
    {
        AnoModel.Id = 0;
        AnoModel.AnoDoCadastro = null;

        var listaDeAnos = _anoRepositorio.ObterListaDeTodos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];
    }
}

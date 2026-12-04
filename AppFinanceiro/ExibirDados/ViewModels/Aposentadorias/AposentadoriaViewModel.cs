using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.ViewModels.Aposentadorias;

public partial class AposentadoriaViewModel : ViewModelBase
{
    public AposentadoriaRepositorio _aposentadoriaRepositorio = new();

    public AposentadoriaModel AposentadoriaModel { get; set; } = new();

    private readonly ObservableCollection<Aposentadoria> _listaDeAposentadorias = [];
    public ReadOnlyObservableCollection<Aposentadoria> ListaDeAposentadorias { get; }

    public AposentadoriaViewModel()
    {
        //Carregar DataGrid e ComboBox de Aposentadorias.
        ListaDeAposentadorias = new ReadOnlyObservableCollection<Aposentadoria>(_listaDeAposentadorias);

        //Atualizar com a Data do Sistema
        AposentadoriaModel.Data = DateTime.Now;

        CarregarListaDeAposentadorias();
    }

    private void CarregarListaDeAposentadorias()
    {
        try
        {
            var listaDeAposentadorias = _aposentadoriaRepositorio.ObterListaDeTodos().OrderByDescending(x => x.Id).ToList();
            _listaDeAposentadorias.Clear();
            foreach (var item in listaDeAposentadorias)
                _listaDeAposentadorias.Add(item);
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public void LimparDados()
    {
        AposentadoriaModel.Id = 0;
        AposentadoriaModel.Data = DateTime.Now;
        AposentadoriaModel.IndiceDoAumento = null;
        AposentadoriaModel.ValorDoAumento = null;
        AposentadoriaModel.AtualizarValor = null;
        AposentadoriaModel.ValorDoBeneficio = null;

        CarregarListaDeAposentadorias();

        if (ListaDeAposentadorias.Count > 0)
            AposentadoriaModel.ValorAnoAnterior = Moeda.Formatar(ListaDeAposentadorias[0].ValorDoBeneficio);
    }

    public override void Dispose()
    {
        _listaDeAposentadorias.Clear();
        base.Dispose();
    }
}

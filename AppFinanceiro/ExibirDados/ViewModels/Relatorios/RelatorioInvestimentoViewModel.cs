using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Listas;
using AppFinanceiro.GerenciarDados.Repositorios;
using AppFinanceiro.GerenciarDados.Repositorios.Relatorios;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Relatorios;

public class RelatorioInvestimentoViewModel : ViewModelBase
{
    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();

    //Lista do Saldo Total da Poupança, Receitas e Investimentos.
    private readonly ObservableCollection<Meses> _listaSaldoTotalPoupancaReceitasInvestimentos = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalPoupancaReceitasInvestimentos { get; }

    private readonly ObservableCollection<Meses> _listaSaldoTotalInvestimento = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalInvestimento { get; }

    private readonly ObservableCollection<Meses> _listaJurosDeInvestimento = [];
    public ReadOnlyObservableCollection<Meses> ListaJurosDeInvestimento { get; }

    private readonly ObservableCollection<Meses> _listaJurosDaPoupancaEInvestimentos = [];
    public ReadOnlyObservableCollection<Meses> ListaJurosDaPoupancaEInvestimentos { get; }

    private FiltrarAno _filtrarInvestimentoPorAno;
    public FiltrarAno FiltrarInvestimentoPorAno
    {
        get => _filtrarInvestimentoPorAno;
        set
        {
            if (_filtrarInvestimentoPorAno != value)
            {
                _filtrarInvestimentoPorAno = value;
                OnPropertyChanged(nameof(FiltrarInvestimentoPorAno));

                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    RelatoriosDeInvestimento();
                });
            }
        }
    }

    public RelatorioInvestimentoViewModel()
    {
        //Carregar DataGrid do Saldo Total da Poupança, Receitas e Investimentos.
        ListaSaldoTotalPoupancaReceitasInvestimentos = new ReadOnlyObservableCollection<Meses>(_listaSaldoTotalPoupancaReceitasInvestimentos);

        //Carregar DataGrid do Saldo Total de Investimento.
        ListaSaldoTotalInvestimento = new ReadOnlyObservableCollection<Meses>(_listaSaldoTotalInvestimento);

        //Carregar DataGrid dos Juros de Investimento.
        ListaJurosDeInvestimento = new ReadOnlyObservableCollection<Meses>(_listaJurosDeInvestimento);

        //Carregar DataGrid dos Juros da Poupança de Investimento.
        ListaJurosDaPoupancaEInvestimentos = new ReadOnlyObservableCollection<Meses>(_listaJurosDaPoupancaEInvestimentos);

        try
        {
            //Carregar ComboBox de Anos.
            var listaDeAnos = FiltrarAnoRepositorio.ObterListaDeAnos().ToList();
            FiltrarAnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<FiltrarAno>(listaDeAnos) : [];

            //Seleciona o primeiro ano disponível para carregar o relatório na abertura da tela.
            var anoPadrao = FiltrarAnoModel.ListaDeAnos.FirstOrDefault();
            if (anoPadrao != null)
            {
                FiltrarAnoModel.PesquisarAno = anoPadrao.PesquisarAno;
                FiltrarInvestimentoPorAno = anoPadrao;
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public void RelatoriosDeInvestimento()
    {
        try
        {
            int anoSelecionado = 0;
            if (FiltrarAnoModel.PesquisarAno > 0)
                anoSelecionado = FiltrarAnoModel.PesquisarAno;

            //Saldo Total da Poupança, Receitas e Investimentos.
            var listaSaldoTotalPoupancaReceitasInvestimentos = RelatorioPoupancaRepositorio
                .RelatorioDoSaldoTotalDaPoupancaReceitasEInvestimentos(anoSelecionado);

            _listaSaldoTotalPoupancaReceitasInvestimentos.Clear();
            foreach (var item in listaSaldoTotalPoupancaReceitasInvestimentos)
                _listaSaldoTotalPoupancaReceitasInvestimentos.Add(item);

            //Saldo Total de Investimento.
            var listaSaldoTotalInvestimento = RelatorioInvestimentoRepositorio
                .RelatorioDoSaldoTotalDeInvestimentos(anoSelecionado);

            _listaSaldoTotalInvestimento.Clear();
            foreach (var item in listaSaldoTotalInvestimento)
                _listaSaldoTotalInvestimento.Add(item);

            //Juros de Investimento.
            var listaJurosDeInvestimento = RelatorioInvestimentoRepositorio
                .RelatorioDosJurosDeInvestimentos(anoSelecionado);

            _listaJurosDeInvestimento.Clear();
            foreach (var item in listaJurosDeInvestimento)
                _listaJurosDeInvestimento.Add(item);

            //Juros da Poupança de Investimento.
            var listaJurosDaPoupancaEInvestimentos = RelatorioInvestimentoRepositorio
                .RelatorioDeJurosDaPoupancaEInvestimentos(anoSelecionado);

            _listaJurosDaPoupancaEInvestimentos.Clear();
            foreach (var item in listaJurosDaPoupancaEInvestimentos)
                _listaJurosDaPoupancaEInvestimentos.Add(item);
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return;
        }
    }

    private ICommand _comandoAtualizarRelatorios;
    public ICommand ComandoAtualizarRelatorios
    {
        get
        {
            _comandoAtualizarRelatorios ??= new RelayCommand(param =>
            {
                try
                {
                    FiltrarAnoModel.PesquisarAno = DateTime.Now.Year;
                    RelatoriosDeInvestimento();
                }
                catch (Exception ex)
                {
                    Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
                    return;
                }
            });
            return _comandoAtualizarRelatorios;
        }
    }

    public override void Dispose()
    {
        _listaSaldoTotalPoupancaReceitasInvestimentos.Clear();
        _listaSaldoTotalInvestimento.Clear();
        _listaJurosDeInvestimento.Clear();
        _listaJurosDaPoupancaEInvestimentos.Clear();
        base.Dispose();
    }
}

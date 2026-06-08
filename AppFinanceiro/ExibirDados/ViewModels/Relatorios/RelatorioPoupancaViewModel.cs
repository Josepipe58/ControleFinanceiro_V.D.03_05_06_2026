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

public class RelatorioPoupancaViewModel : ViewModelBase
{
    public AnoModel AnoModel { get; set; } = new();
    
    private readonly ObservableCollection<Meses> _listaSaldoTotalPoupancaReceitasInvestimentos = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalPoupancaReceitasInvestimentos { get; }

    private readonly ObservableCollection<Meses> _listaSaldoTotalPoupanca = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalPoupanca { get; }

    private readonly ObservableCollection<Meses> _listaJurosDaPoupanca = [];
    public ReadOnlyObservableCollection<Meses> ListaJurosDaPoupanca { get; }

    private readonly ObservableCollection<Meses> _listaDepositosJurosSaques = [];
    public ReadOnlyObservableCollection<Meses> ListaDepositosJurosSaques { get; }

    private readonly ObservableCollection<Meses> _listaPagamentosTransferencias = [];
    public ReadOnlyObservableCollection<Meses> ListaPagamentosTransferencias { get; }

    private Ano _filtrarPoupancaPorAno;
    public Ano FiltrarPoupancaPorAno
    {
        get => _filtrarPoupancaPorAno;
        set
        {
            if (_filtrarPoupancaPorAno != value)
            {
                _filtrarPoupancaPorAno = value;
                OnPropertyChanged(nameof(FiltrarPoupancaPorAno));

                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    RelatoriosDaPoupanca();
                });
            }
        }
    }

    public RelatorioPoupancaViewModel()
    {
        //Carregar DataGrid do Saldo Total da Poupança, Receitas e Investimentos.
        ListaSaldoTotalPoupancaReceitasInvestimentos = 
            new ReadOnlyObservableCollection<Meses>(_listaSaldoTotalPoupancaReceitasInvestimentos);

        //Carregar DataGrid do Saldo Total da Poupança.
        ListaSaldoTotalPoupanca = new ReadOnlyObservableCollection<Meses>(_listaSaldoTotalPoupanca);

        //Carregar DataGrid dos Juros da Poupança.
        ListaJurosDaPoupanca = new ReadOnlyObservableCollection<Meses>(_listaJurosDaPoupanca);

        //Carregar DataGrid dos Rendimentos entre Depósitos, Juros e Saques.
        ListaDepositosJurosSaques = new ReadOnlyObservableCollection<Meses>(_listaDepositosJurosSaques);

        //Carregar DataGrid de Pagamentos e Tranferências.
        ListaPagamentosTransferencias = new ReadOnlyObservableCollection<Meses>(_listaPagamentosTransferencias);

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];
    }

    public void RelatoriosDaPoupanca()
    {
        try
        {
            int anoSelecionado = 0;
            if (!string.IsNullOrEmpty(AnoModel.AnoDoCadastro))
                anoSelecionado = Convert.ToInt32(AnoModel.AnoDoCadastro);

            //Saldo Total da Poupança, Receitas e Investimentos.
            // Recebe resultado do repositório e atualiza a coleção existente
            var listaPoupancaReceitasInvestimentos = RelatorioPoupancaRepositorio
                .RelatorioDoSaldoTotalDaPoupancaReceitasEInvestimentos(anoSelecionado) ?? [];

            _listaSaldoTotalPoupancaReceitasInvestimentos.Clear();
            foreach (var item in listaPoupancaReceitasInvestimentos)
                _listaSaldoTotalPoupancaReceitasInvestimentos.Add(item);

            //Saldo Total da Poupança.
            var listaSaldoTotalPoupanca = RelatorioPoupancaRepositorio
                .RelatorioDoSaldoTotalDaPoupanca(anoSelecionado) ?? [];

            _listaSaldoTotalPoupanca.Clear();
            foreach (var item in listaSaldoTotalPoupanca)
                _listaSaldoTotalPoupanca.Add(item);

            //Juros da Poupança.
            var listaJurosDaPoupanca = RelatorioPoupancaRepositorio
                .RelatorioDosJurosDaPoupanca(anoSelecionado) ?? [];

            _listaJurosDaPoupanca.Clear();
            foreach (var item in listaJurosDaPoupanca)
                _listaJurosDaPoupanca.Add(item);

            //Rendimentos entre Depósitos, Juros e Saques.
            var listaDepositosJurosSaques = RelatorioPoupancaRepositorio
                .RelatorioDosRendimentosEntreDepositosJurosESaques(anoSelecionado) ?? [];

            _listaDepositosJurosSaques.Clear();
            foreach (var item in listaDepositosJurosSaques)
                _listaDepositosJurosSaques.Add(item);

            //Pagamentos e Tranferências.
            var listaPagamentosTransferencias = RelatorioPoupancaRepositorio
                .RelatorioDePagamentosETranferencias(anoSelecionado) ?? [];

            _listaPagamentosTransferencias.Clear();
            foreach (var item in listaPagamentosTransferencias)
                _listaPagamentosTransferencias.Add(item);
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatoriosDaPoupanca";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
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
                    AnoModel.AnoDoCadastro = DateTime.Now.Year.ToString();
                    RelatoriosDaPoupanca();
                }
                catch (Exception ex)
                {
                    Mensagens.NomeDoMetodo = "Atualizar";
                    Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    return;
                }
            });
            return _comandoAtualizarRelatorios;
        }
    }
}

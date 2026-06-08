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
    public AnoModel AnoModel { get; set; } = new();

    //Lista do Saldo Total da Poupança, Receitas e Investimentos.
    private readonly ObservableCollection<Meses> _listaSaldoTotalPoupancaReceitasInvestimentos = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalPoupancaReceitasInvestimentos { get; }

    private readonly ObservableCollection<Meses> _listaSaldoTotalInvestimento = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalInvestimento { get; }

    private readonly ObservableCollection<Meses> _listaJurosDeInvestimento = [];
    public ReadOnlyObservableCollection<Meses> ListaJurosDeInvestimento { get; }

    private readonly ObservableCollection<Meses> _listaJurosDaPoupancaEInvestimentos = [];
    public ReadOnlyObservableCollection<Meses> ListaJurosDaPoupancaEInvestimentos { get; }

    private Ano _filtrarInvestimentoPorAno;
    public Ano FiltrarInvestimentoPorAno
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

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];
    }

    public void RelatoriosDeInvestimento()
    {
        try
        {
            int anoSelecionado = 0;
            if (!string.IsNullOrEmpty(AnoModel.AnoDoCadastro))
                anoSelecionado = Convert.ToInt32(AnoModel.AnoDoCadastro);

            //Saldo Total da Poupança, Receitas e Investimentos.
            var listaSaldoTotalPoupancaReceitasInvestimentos = RelatorioPoupancaRepositorio
                .RelatorioDoSaldoTotalDaPoupancaReceitasEInvestimentos(anoSelecionado) ?? [];

            _listaSaldoTotalPoupancaReceitasInvestimentos.Clear();
            foreach (var item in listaSaldoTotalPoupancaReceitasInvestimentos)
                _listaSaldoTotalPoupancaReceitasInvestimentos.Add(item);

            //Saldo Total de Investimento.
            var listaSaldoTotalInvestimento = RelatorioInvestimentoRepositorio
                .RelatorioDoSaldoTotalDeInvestimentos(anoSelecionado) ?? [];

            _listaSaldoTotalInvestimento.Clear();
            foreach (var item in listaSaldoTotalInvestimento)
                _listaSaldoTotalInvestimento.Add(item);

            //Juros de Investimento.
            var listaJurosDeInvestimento = RelatorioInvestimentoRepositorio
                .RelatorioDosJurosDeInvestimentos(anoSelecionado) ?? [];

            _listaJurosDeInvestimento.Clear();
            foreach (var item in listaJurosDeInvestimento)
                _listaJurosDeInvestimento.Add(item);

            //Juros da Poupança de Investimento.
            var listaJurosDaPoupancaEInvestimentos = RelatorioInvestimentoRepositorio
                .RelatorioDeJurosDaPoupancaEInvestimentos(anoSelecionado) ?? [];

            _listaJurosDaPoupancaEInvestimentos.Clear();
            foreach (var item in listaJurosDaPoupancaEInvestimentos)
                _listaJurosDaPoupancaEInvestimentos.Add(item);
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatoriosDaInvestimento";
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
                    RelatoriosDeInvestimento();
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

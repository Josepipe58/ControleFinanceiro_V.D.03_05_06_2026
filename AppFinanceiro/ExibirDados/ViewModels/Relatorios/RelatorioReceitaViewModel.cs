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

public class RelatorioReceitaViewModel : ViewModelBase
{
    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();

    private readonly ObservableCollection<Meses> _listaDeBeneficiosDoINSS = [];
    public ReadOnlyObservableCollection<Meses> ListaDeBeneficiosDoINSS { get; }

    private readonly ObservableCollection<Meses> _listaDeBeneficiosJurosEInvestimentos = [];
    public ReadOnlyObservableCollection<Meses> ListaDeBeneficiosJurosEInvestimentos { get; }

    private readonly ObservableCollection<Meses> _listaDeDescontosNoBeneficio = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDescontosNoBeneficio { get; }

    private readonly ObservableCollection<Meses> _listaFluxoDeCaixa = [];
    public ReadOnlyObservableCollection<Meses> ListaFluxoDeCaixa { get; }

    private readonly ObservableCollection<Meses> _listaDoSaldoCarteira = [];
    public ReadOnlyObservableCollection<Meses> ListaDoSaldoCarteira { get; }

    private FiltrarAno _filtrarReceitaPorAno;
    public FiltrarAno FiltrarReceitaPorAno
    {
        get => _filtrarReceitaPorAno;
        set
        {
            if (_filtrarReceitaPorAno != value)
            {
                _filtrarReceitaPorAno = value;
                OnPropertyChanged(nameof(FiltrarReceitaPorAno));

                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    RelatoriosDeReceitas();
                });
            }
        }
    }

    public RelatorioReceitaViewModel()
    {
        //Carregar DataGrid do Benefícios do INSS.
        ListaDeBeneficiosDoINSS = new ReadOnlyObservableCollection<Meses>(_listaDeBeneficiosDoINSS);

        //Carregar DataGrid do Benefícios do INSS, Juros da Poupança e Investimentos.
        ListaDeBeneficiosJurosEInvestimentos = new ReadOnlyObservableCollection<Meses>(_listaDeBeneficiosJurosEInvestimentos);

        //Carregar DataGrid do Descontos no Benefício.
        ListaDeDescontosNoBeneficio = new ReadOnlyObservableCollection<Meses>(_listaDeDescontosNoBeneficio);

        //Carregar DataGrid do Fluxo de Caixa - Receitas Menos Despesas.
        ListaFluxoDeCaixa = new ReadOnlyObservableCollection<Meses>(_listaFluxoDeCaixa);

        //Carregar DataGrid do Saldo da Carteira.
        ListaDoSaldoCarteira = new ReadOnlyObservableCollection<Meses>(_listaDoSaldoCarteira);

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
                FiltrarReceitaPorAno = anoPadrao;
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public void RelatoriosDeReceitas()
    {
        try
        {
            int anoSelecionado = 0;
            if (FiltrarAnoModel.PesquisarAno > 0)
                anoSelecionado = FiltrarAnoModel.PesquisarAno;

            //Benefícios do INSS.
            var listaDeBeneficiosDoINSS = RelatorioReceitasRepositorio
                .RelatorioDeBenefíciosDoINSS(anoSelecionado);

            _listaDeBeneficiosDoINSS.Clear();
            foreach (var item in listaDeBeneficiosDoINSS)
                _listaDeBeneficiosDoINSS.Add(item);

            //Benefícios do INSS, Juros da Poupança e Investimentos.
            var listaDeBeneficiosJurosEInvestimentos = RelatorioReceitasRepositorio
                .RelatorioDeTodasAsReceitas(anoSelecionado);

            _listaDeBeneficiosJurosEInvestimentos.Clear();
            foreach (var item in listaDeBeneficiosJurosEInvestimentos)
                _listaDeBeneficiosJurosEInvestimentos.Add(item);

            //Descontos no Benefício.
            var listaDeDescontosNoBeneficio = RelatorioReceitasRepositorio
                .RelatorioDeDescontosNoBeneficioDoINSS(anoSelecionado);

            _listaDeDescontosNoBeneficio.Clear();
            foreach (var item in listaDeDescontosNoBeneficio)
                _listaDeDescontosNoBeneficio.Add(item);

            //Fluxo de Caixa - Receitas Menos Despesas.
            var listaFluxoDeCaixa = RelatorioReceitasRepositorio
                .RelatorioDoFluxoDeCaixaReceitasMenosDespesas(anoSelecionado);

            _listaFluxoDeCaixa.Clear();
            foreach (var item in listaFluxoDeCaixa)
                _listaFluxoDeCaixa.Add(item);

            //Saldo da Carteira.
            var listaDoSaldoCarteira = RelatorioReceitasRepositorio
                .RelatorioDoSaldoDaCarteiraPorMesEAno(anoSelecionado);

            _listaDoSaldoCarteira.Clear();
            foreach (var item in listaDoSaldoCarteira)
                _listaDoSaldoCarteira.Add(item);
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
                    RelatoriosDeReceitas();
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
        _listaDeBeneficiosDoINSS.Clear();
        _listaDeBeneficiosJurosEInvestimentos.Clear();
        _listaDeDescontosNoBeneficio.Clear();
        _listaFluxoDeCaixa.Clear();
        _listaDoSaldoCarteira.Clear();
        base.Dispose();
    }
}

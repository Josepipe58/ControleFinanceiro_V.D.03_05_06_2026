using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Categorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.ExibirDados.Models.Consultas;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Listas;
using AppFinanceiro.GerenciarDados.Repositorios;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using AppFinanceiro.GerenciarDados.Repositorios.Consultas;
using AppFinanceiro.GerenciarDados.Repositorios.Relatorios;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.ViewModels.Poupancas;

public partial class PoupancaViewModel : ViewModelBase
{
    public SaldoFinanceiroRepositorio _saldoFinanceiroRepositorio = new();
    public CategoriaRepositorio _categoriaRepositorio = new();
    public FiltrarAnoRepositorio _anoRepositorio = new();

    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public PoupancaModel PoupancaModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();
    public List<string> OperacoesPoupanca { get; } = ListaTiposOperacoes.ListaOperacoesPoupanca();

    private readonly ObservableCollection<Poupanca> _listaDePoupancas = [];
    public ReadOnlyObservableCollection<Poupanca> ListaDePoupancas { get; }

    private readonly ObservableCollection<Meses> _listaSaldoTotalPoupanca = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalPoupanca { get; }

    private FiltrarAno _filtrarPoupancaPorAno;
    public FiltrarAno FiltrarPoupancaPorAno
    {
        get => _filtrarPoupancaPorAno;
        set
        {
            if (_filtrarPoupancaPorAno != value)
            {
                _filtrarPoupancaPorAno = value;
                OnPropertyChanged(nameof(FiltrarPoupancaPorAno));
                SaldoDaCarteiraPoupancaEInvestimentos();
                ObterListas();
            }
        }
    }

    //Propriedade do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de Subcategorias.
    private Categoria _categoriaSelecionada;
    public Categoria CategoriaSelecionada
    {
        get => _categoriaSelecionada;
        set
        {
            if (_categoriaSelecionada != value)
            {
                _categoriaSelecionada = value;
                OnPropertyChanged(nameof(CategoriaSelecionada));
                ObterListaDeSubcategorias();

            }
        }
    }

    public PoupancaViewModel()
    {
        //Carregar DataGrid de despesas.
        ListaDePoupancas = new ReadOnlyObservableCollection<Poupanca>(_listaDePoupancas);

        //Carregar DataGrid de valores.
        ListaSaldoTotalPoupanca = new ReadOnlyObservableCollection<Meses>(_listaSaldoTotalPoupanca);

        try
        {
            //Carregar ComboBox de Anos.
            var listaDeAnos = FiltrarAnoRepositorio.ObterListaDeAnos().ToList();
            FiltrarAnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<FiltrarAno>(listaDeAnos) : [];

            //Seleciona o primeiro ano disponível para carregar os dados na abertura da tela.
            FiltrarPoupancaPorAno = FiltrarAnoModel.ListaDeAnos.FirstOrDefault();

            //Carregar ComboBox de Categorias.
            var listadecategorias = _categoriaRepositorio.ObterListaDeTodos().Where(x => x.FiltrarCategoriaId == 2).ToList();
            CategoriaModel.ListaDeCategorias = listadecategorias != null ? new ObservableCollection<Categoria>(listadecategorias) : [];

            //Seleciona a primeira categoria disponível para carregar as subcategorias.
            CategoriaSelecionada = CategoriaModel.ListaDeCategorias.FirstOrDefault();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de Subcategorias.
    private void ObterListaDeSubcategorias()
    {
        try
        {
            if (CategoriaSelecionada != null)
            {
                SubcategoriaModel.ListaDeSubcategorias = [.. SubcategoriaRepositorio.ObterSubcategoriasPorId(CategoriaSelecionada.Id)];
                SubcategoriaModel.IndiceSelecionadoSubcategoria = 0;
            }
            else
            {
                SubcategoriaModel.ListaDeSubcategorias = [];
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public void ObterListas()
    {
        try
        {
            var listaDePoupancas = new ObservableCollection<Poupanca>();
            var listaSaldoTotalPoupanca = new ObservableCollection<Meses>();
            if (FiltrarPoupancaPorAno != null)
            {
                //Carregar DataGrid de dados.
                listaDePoupancas = [.. PoupancaRepositorio.ObterPoupancaPorAno(Convert.ToInt32(FiltrarPoupancaPorAno.PesquisarAno))];
                _listaDePoupancas.Clear();
                foreach (var item in listaDePoupancas)
                    _listaDePoupancas.Add(item);

                //Carregar DataGrid de valores.
                listaSaldoTotalPoupanca = [.. RelatorioPoupancaRepositorio
                    .RelatorioDoSaldoTotalDaPoupanca(Convert.ToInt32(FiltrarPoupancaPorAno.PesquisarAno))];
                _listaSaldoTotalPoupanca.Clear();
                foreach (var item in listaSaldoTotalPoupanca)
                    _listaSaldoTotalPoupanca.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDePoupancas = [.. PoupancaRepositorio.ObterPoupancaPorAno(Convert.ToInt32(DateTime.Now.Year))];
                _listaDePoupancas.Clear();
                foreach (var item in listaDePoupancas)
                    _listaDePoupancas.Add(item);

                //Carregar DataGrid de valores.
                listaSaldoTotalPoupanca = [.. RelatorioPoupancaRepositorio
                    .RelatorioDoSaldoTotalDaPoupanca(Convert.ToInt32(DateTime.Now.Year))];
                _listaSaldoTotalPoupanca.Clear();
                foreach (var item in listaSaldoTotalPoupanca)
                    _listaSaldoTotalPoupanca.Add(item);
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return;
        }
    }

    public void SaldoDaCarteiraPoupancaEInvestimentos()
    {
        try
        {
            int ano = FiltrarPoupancaPorAno != null
                ? Convert.ToInt32(FiltrarPoupancaPorAno.PesquisarAno)
                : DateTime.Now.Year;

            //Saldo da Carteira                    
            SaldoFinanceiroModel.SaldoDaCarteira = _saldoFinanceiroRepositorio
                .ObterSaldoDaCarteira(ano);

            //Saldo da Poupança
            SaldoFinanceiroModel.SaldoDaPoupanca = _saldoFinanceiroRepositorio
                .ObterSaldoDaPoupanca(ano);

            //Saldo de Investimentos 
            SaldoFinanceiroModel.SaldoDeInvestimento = _saldoFinanceiroRepositorio
                .ObterSaldoDeInvestimento(ano);

            //Saldo Total da Poupança e de Investimentos 
            SaldoFinanceiroModel.SaldoTotal = SaldoFinanceiroModel.SaldoDaPoupanca + SaldoFinanceiroModel.SaldoDeInvestimento;
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return;
        }
    }

    public void LimparDados()
    {
        try
        {
            PoupancaModel.Id = 0;
            PoupancaModel.Valor = "";

            var listaDePoupancas = new ObservableCollection<Poupanca>(PoupancaRepositorio.ObterPoupancaPorAno(PoupancaModel.Data.Year));
            _listaDePoupancas.Clear();
            foreach (var item in listaDePoupancas)
                _listaDePoupancas.Add(item);

            var listaSaldoTotalPoupanca = new ObservableCollection<Meses>(RelatorioPoupancaRepositorio
                .RelatorioDoSaldoTotalDaPoupanca(Convert.ToInt32(DateTime.Now.Year)));
            _listaSaldoTotalPoupanca.Clear();
            foreach (var item in listaSaldoTotalPoupanca)
                _listaSaldoTotalPoupanca.Add(item);

            SaldoDaCarteiraPoupancaEInvestimentos();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public override void Dispose()
    {
        _listaDePoupancas.Clear();
        _listaSaldoTotalPoupanca.Clear();
        base.Dispose();
    }
}

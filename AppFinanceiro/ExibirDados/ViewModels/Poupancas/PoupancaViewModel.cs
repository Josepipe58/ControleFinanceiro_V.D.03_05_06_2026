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
    public CategoriaRepositorio _categoriaRepositorio = new();
    public AnoRepositorio _anoRepositorio = new();

    public AnoModel AnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public PoupancaModel PoupancaModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();
    public List<string> OperacoesPoupanca { get; } = ListaTiposOperacoes.ListaOperacoesPoupanca();

    private readonly ObservableCollection<Poupanca> _listaDePoupancas = [];
    public ReadOnlyObservableCollection<Poupanca> ListaDePoupancas { get; }

    private readonly ObservableCollection<Meses> _listaSaldoTotalPoupanca = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalPoupanca { get; }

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

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];

        //Carregar ComboBox de Categorias.
        var listadecategorias = _categoriaRepositorio.ObterListaDeTodos()?.Where(x => x.FiltrarCategoriaId == 2).ToList();
        CategoriaModel.ListaDeCategorias = listadecategorias != null ? new ObservableCollection<Categoria>(listadecategorias) : [];
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de Subcategorias.
    private void ObterListaDeSubcategorias()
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

    public void ObterListas()
    {
        try
        {
            var listaDePoupancas = new ObservableCollection<Poupanca>();
            var listaSaldoTotalPoupanca = new ObservableCollection<Meses>();
            if (FiltrarPoupancaPorAno != null)
            {
                //Carregar DataGrid de dados.
                listaDePoupancas = [.. PoupancaRepositorio.ObterPoupancaPorAno(Convert.ToInt32(FiltrarPoupancaPorAno.AnoDoCadastro)) ?? []];
                _listaDePoupancas.Clear();
                foreach (var item in listaDePoupancas)
                    _listaDePoupancas.Add(item);

                //Carregar DataGrid de valores.
                listaSaldoTotalPoupanca = [.. RelatorioPoupancaRepositorio
                    .RelatorioDoSaldoTotalDaPoupanca(Convert.ToInt32(FiltrarPoupancaPorAno.AnoDoCadastro)) 
                    ?? new ObservableCollection<Meses>()];
                _listaSaldoTotalPoupanca.Clear();
                foreach (var item in listaSaldoTotalPoupanca)
                    _listaSaldoTotalPoupanca.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDePoupancas = [.. PoupancaRepositorio.ObterPoupancaPorAno(Convert.ToInt32(DateTime.Now.Year)) ?? []];
                _listaDePoupancas.Clear();
                foreach (var item in listaDePoupancas)
                    _listaDePoupancas.Add(item);

                //Carregar DataGrid de valores.
                listaSaldoTotalPoupanca = [.. RelatorioPoupancaRepositorio
                    .RelatorioDoSaldoTotalDaPoupanca(Convert.ToInt32(DateTime.Now.Year)) 
                    ?? new ObservableCollection<Meses>()];
                _listaSaldoTotalPoupanca.Clear();
                foreach (var item in listaSaldoTotalPoupanca)
                    _listaSaldoTotalPoupanca.Add(item);
            }
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }

    public void SaldoDaCarteiraPoupancaEInvestimentos()
    {
        try
        {
            //Saldo da Carteira                    
            SaldoFinanceiroModel.SaldoDaCarteira = SaldoFinanceiroRepositorio
                .ObterSaldoDaCarteira(Convert.ToInt32(FiltrarPoupancaPorAno.AnoDoCadastro));

            //Saldo da Poupança
            SaldoFinanceiroModel.SaldoDaPoupanca = SaldoFinanceiroRepositorio
                .ObterSaldoDaPoupanca(Convert.ToInt32(FiltrarPoupancaPorAno.AnoDoCadastro));

            //Saldo de Investimentos 
            SaldoFinanceiroModel.SaldoDeInvestimento = SaldoFinanceiroRepositorio
                .ObterSaldoDeInvestimento(Convert.ToInt32(FiltrarPoupancaPorAno.AnoDoCadastro));

            //Saldo Total da Poupança e de Investimentos 
            SaldoFinanceiroModel.SaldoTotal = SaldoFinanceiroModel.SaldoDaPoupanca + SaldoFinanceiroModel.SaldoDeInvestimento;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "SaldoDaCarteiraPoupancaEInvestimentos";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }

    public void LimparDados()
    {
        PoupancaModel.Id = 0;
        PoupancaModel.Valor = "";

        var listaDePoupancas = new ObservableCollection<Poupanca>(PoupancaRepositorio.ObterPoupancaPorAno(PoupancaModel.Data.Year) ?? []);
        _listaDePoupancas.Clear();
        foreach (var item in listaDePoupancas)
            _listaDePoupancas.Add(item);

        var listaSaldoTotalPoupanca = new ObservableCollection<Meses>(RelatorioPoupancaRepositorio
            .RelatorioDoSaldoTotalDaPoupanca(Convert.ToInt32(DateTime.Now.Year)) ?? new ObservableCollection<Meses>());
        _listaSaldoTotalPoupanca.Clear();
        foreach (var item in listaSaldoTotalPoupanca)
            _listaSaldoTotalPoupanca.Add(item);

        SaldoDaCarteiraPoupancaEInvestimentos();
    }
}

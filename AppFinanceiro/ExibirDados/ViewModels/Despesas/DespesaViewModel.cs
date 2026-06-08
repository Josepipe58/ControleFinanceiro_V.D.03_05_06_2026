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

namespace AppFinanceiro.ExibirDados.ViewModels.Despesas;

public partial class DespesaViewModel : ViewModelBase
{
    public CategoriaRepositorio _categoriaRepositorio = new();
    public AnoRepositorio _anoRepositorio = new();
    //public ObservableCollection<Despesa> listaDeDespesas = [];   

    public AnoModel AnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public DespesaModel DespesaModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();

    private readonly ObservableCollection<Despesa> _listaDeDespesas = [];
    public ReadOnlyObservableCollection<Despesa> ListaDeDespesas { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasGerais = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasGerais { get; }

    private Ano _filtrarDespesaPorAno;
    public Ano FiltrarDespesaPorAno
    {
        get => _filtrarDespesaPorAno;
        set
        {
            if (_filtrarDespesaPorAno != value)
            {
                _filtrarDespesaPorAno = value;
                OnPropertyChanged(nameof(FiltrarDespesaPorAno));
                SaldoDaCarteiraPoupancaEInvestimentos();
                ObterListas();
            }
        }
    }

    //Propriedade do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de SubCategorias.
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

    public DespesaViewModel()
    {
        //Carregar DataGrid de despesas.
        ListaDeDespesas = new ReadOnlyObservableCollection<Despesa>(_listaDeDespesas);

        //Carregar DataGrid de valores.
        ListaDeDespesasGerais = new ReadOnlyObservableCollection<Meses>(_listaDeDespesasGerais);

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];

        //Carregar ComboBox de Categorias.
        var listadecategorias = _categoriaRepositorio.ObterListaDeTodos()?.Where(x => x.FiltrarCategoriaId == 1).ToList();
        CategoriaModel.ListaDeCategorias = listadecategorias != null ? new ObservableCollection<Categoria>(listadecategorias) : [];
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de SubCategorias.
    private void ObterListaDeSubcategorias()
    {
        if (CategoriaSelecionada != null)
        {
            SubcategoriaModel.ListaDeSubcategorias = [.. SubcategoriaRepositorio
                .ObterSubcategoriasPorId(CategoriaSelecionada.Id) ?? []];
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
            var listaDeDespesas = new ObservableCollection<Despesa>();
            var listaDeDespesasGerais = new ObservableCollection<Meses>();
            if (FiltrarDespesaPorAno != null)
            {
                //Carregar DataGrid de dados.
                listaDeDespesas = [.. DespesaRepositorio.ObterDespesaPorAno(Convert.ToInt32(FiltrarDespesaPorAno.AnoDoCadastro)) ?? []];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                //Carregar DataGrid de valores.
                listaDeDespesasGerais = [.. RelatorioDespesaRepositorio
                    .RelatorioDeDespesasGerais(Convert.ToInt32(FiltrarDespesaPorAno.AnoDoCadastro)) 
                    ?? new ObservableCollection<Meses>() ];
                _listaDeDespesasGerais.Clear();
                foreach (var item in listaDeDespesasGerais)
                    _listaDeDespesasGerais.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDeDespesas = [.. DespesaRepositorio.ObterDespesaPorAno(Convert.ToInt32(DateTime.Now.Year)) ?? [] ];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                //Carregar DataGrid de valores.
                listaDeDespesasGerais = [.. RelatorioDespesaRepositorio
                    .RelatorioDeDespesasGerais(Convert.ToInt32(DateTime.Now.Year)) 
                    ?? new ObservableCollection<Meses>()];
                _listaDeDespesasGerais.Clear();
                foreach (var item in listaDeDespesasGerais)
                    _listaDeDespesasGerais.Add(item);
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
                .ObterSaldoDaCarteira(Convert.ToInt32(FiltrarDespesaPorAno.AnoDoCadastro));

            //Saldo da Poupança
            SaldoFinanceiroModel.SaldoDaPoupanca = SaldoFinanceiroRepositorio
                .ObterSaldoDaPoupanca(Convert.ToInt32(FiltrarDespesaPorAno.AnoDoCadastro));

            //Saldo de Investimentos 
            SaldoFinanceiroModel.SaldoDeInvestimento = SaldoFinanceiroRepositorio
                .ObterSaldoDeInvestimento(Convert.ToInt32(FiltrarDespesaPorAno.AnoDoCadastro));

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
        DespesaModel.Id = 0;
        DespesaModel.Valor = "";

        var listaDeDespesas = new ObservableCollection<Despesa>(DespesaRepositorio
            .ObterDespesaPorAno(DespesaModel.Data.Year) ?? []);
        _listaDeDespesas.Clear();
        foreach (var item in listaDeDespesas)
            _listaDeDespesas.Add(item);

        var listaDeDespesasGerais = new ObservableCollection<Meses>(RelatorioDespesaRepositorio
            .RelatorioDeDespesasGerais(Convert.ToInt32(DateTime.Now.Year))
            ?? new ObservableCollection<Meses>());
        _listaDeDespesasGerais.Clear();
        foreach (var item in listaDeDespesasGerais)
            _listaDeDespesasGerais.Add(item);

        SaldoDaCarteiraPoupancaEInvestimentos();
    }
}

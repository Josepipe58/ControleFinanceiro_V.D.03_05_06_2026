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
    public SaldoFinanceiroRepositorio _saldoFinanceiroRepositorio = new();
    public CategoriaRepositorio _categoriaRepositorio = new();
    public FiltrarAnoRepositorio _anoRepositorio = new();

    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public DespesaModel DespesaModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();

    private readonly ObservableCollection<Despesa> _listaDeDespesas = [];
    public ReadOnlyObservableCollection<Despesa> ListaDeDespesas { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasGerais = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasGerais { get; }

    private FiltrarAno _filtrarDespesaPorAno;
    public FiltrarAno FiltrarDespesaPorAno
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

        try
        {
            //Carregar ComboBox de Anos.
            var listaDeAnos = FiltrarAnoRepositorio.ObterListaDeAnos().ToList();
            FiltrarAnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<FiltrarAno>(listaDeAnos) : [];

            //Seleciona o primeiro ano disponível para carregar os dados na abertura da tela.
            FiltrarDespesaPorAno = FiltrarAnoModel.ListaDeAnos.FirstOrDefault();

            //Carregar ComboBox de Categorias.
            var listadecategorias = _categoriaRepositorio.ObterListaDeTodos().Where(x => x.FiltrarCategoriaId == 1).ToList();
            CategoriaModel.ListaDeCategorias = listadecategorias != null ? new ObservableCollection<Categoria>(listadecategorias) : [];

            //Seleciona a primeira categoria disponível para carregar as subcategorias.
            CategoriaSelecionada = CategoriaModel.ListaDeCategorias.FirstOrDefault();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de SubCategorias.
    private void ObterListaDeSubcategorias()
    {
        try
        {
            if (CategoriaSelecionada != null)
            {
                SubcategoriaModel.ListaDeSubcategorias = [.. SubcategoriaRepositorio
                    .ObterSubcategoriasPorId(CategoriaSelecionada.Id)];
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
            var listaDeDespesas = new ObservableCollection<Despesa>();
            var listaDeDespesasGerais = new ObservableCollection<Meses>();
            if (FiltrarDespesaPorAno != null)
            {
                //Carregar DataGrid de dados.
                listaDeDespesas = [.. DespesaRepositorio.ObterDespesaPorAno(Convert.ToInt32(FiltrarDespesaPorAno.PesquisarAno))];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                //Carregar DataGrid de valores.
                listaDeDespesasGerais = [.. RelatorioDespesaRepositorio
                    .RelatorioDeDespesasGerais(Convert.ToInt32(FiltrarDespesaPorAno.PesquisarAno))];
                _listaDeDespesasGerais.Clear();
                foreach (var item in listaDeDespesasGerais)
                    _listaDeDespesasGerais.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDeDespesas = [.. DespesaRepositorio.ObterDespesaPorAno(Convert.ToInt32(DateTime.Now.Year))];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                //Carregar DataGrid de valores.
                listaDeDespesasGerais = [.. RelatorioDespesaRepositorio
                    .RelatorioDeDespesasGerais(Convert.ToInt32(DateTime.Now.Year))];
                _listaDeDespesasGerais.Clear();
                foreach (var item in listaDeDespesasGerais)
                    _listaDeDespesasGerais.Add(item);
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
            int ano = FiltrarDespesaPorAno != null
                ? Convert.ToInt32(FiltrarDespesaPorAno.PesquisarAno)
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
            DespesaModel.Id = 0;
            DespesaModel.Valor = "";

            var listaDeDespesas = new ObservableCollection<Despesa>(DespesaRepositorio
                .ObterDespesaPorAno(DespesaModel.Data.Year));
            _listaDeDespesas.Clear();
            foreach (var item in listaDeDespesas)
                _listaDeDespesas.Add(item);

            var listaDeDespesasGerais = new ObservableCollection<Meses>(RelatorioDespesaRepositorio
                .RelatorioDeDespesasGerais(Convert.ToInt32(DateTime.Now.Year)));
            _listaDeDespesasGerais.Clear();
            foreach (var item in listaDeDespesasGerais)
                _listaDeDespesasGerais.Add(item);

            SaldoDaCarteiraPoupancaEInvestimentos();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public override void Dispose()
    {
        _listaDeDespesas.Clear();
        _listaDeDespesasGerais.Clear();
        base.Dispose();
    }
}

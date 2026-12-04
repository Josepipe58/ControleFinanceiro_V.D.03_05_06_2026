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

namespace AppFinanceiro.ExibirDados.ViewModels.Investimentos;

public partial class InvestimentoViewModel : ViewModelBase
{
    public SaldoFinanceiroRepositorio _saldoFinanceiroRepositorio = new();
    public CategoriaRepositorio _categoriaRepositorio = new();
    public FiltrarAnoRepositorio _anoRepositorio = new();

    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public InvestimentoModel InvestimentoModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();
    public List<string> OperacoesInvestimento { get; } = ListaTiposOperacoes.ListaOperacoesInvestimento();

    private readonly ObservableCollection<Investimento> _listaDeInvestimentos = [];
    public ReadOnlyObservableCollection<Investimento> ListaDeInvestimentos { get; } 
    
    private readonly ObservableCollection<Meses> _listaSaldoTotalInvestimento = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalInvestimento { get; }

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

    public InvestimentoViewModel()
    {
        //Carregar DataGrid de investimentos.
        ListaDeInvestimentos = new ReadOnlyObservableCollection<Investimento>(_listaDeInvestimentos);

        //Carregar DataGrid de valores.
        ListaSaldoTotalInvestimento = new ReadOnlyObservableCollection<Meses>(_listaSaldoTotalInvestimento);

        try
        {
            //Carregar ComboBox de Anos.
            var listaDeAnos = FiltrarAnoRepositorio.ObterListaDeAnos().ToList();
            FiltrarAnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<FiltrarAno>(listaDeAnos) : [];

            //Seleciona o primeiro ano disponível para carregar os dados na abertura da tela.
            FiltrarInvestimentoPorAno = FiltrarAnoModel.ListaDeAnos.FirstOrDefault();

            //Carregar ComboBox de Categorias.
            var listadecategorias = _categoriaRepositorio.ObterListaDeTodos().Where(x => x.FiltrarCategoriaId == 4).ToList();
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
                SubcategoriaModel.ListaDeSubcategorias = [.. SubcategoriaRepositorio
                    .ObterSubcategoriasPorId(CategoriaSelecionada.Id).ToList()];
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
            var listaDeInvestimentos = new ObservableCollection<Investimento>();
            var listaSaldoTotalInvestimento = new ObservableCollection<Meses>();
            if (FiltrarInvestimentoPorAno != null)
            {
                //Carregar DataGrid de dados.
                listaDeInvestimentos = [.. InvestimentoRepositorio
                    .ObterInvestimentoPorAno(Convert.ToInt32(FiltrarInvestimentoPorAno.PesquisarAno))];
                _listaDeInvestimentos.Clear();
                foreach (var item in listaDeInvestimentos)
                    _listaDeInvestimentos.Add(item);

                //Carregar DataGrid de valores
                listaSaldoTotalInvestimento = [.. RelatorioInvestimentoRepositorio
                    .RelatorioDoSaldoTotalDeInvestimentos(Convert.ToInt32(FiltrarInvestimentoPorAno.PesquisarAno))];
                _listaSaldoTotalInvestimento.Clear();
                foreach (var item in listaSaldoTotalInvestimento)
                    _listaSaldoTotalInvestimento.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDeInvestimentos = [.. InvestimentoRepositorio.ObterInvestimentoPorAno(Convert.ToInt32(DateTime.Now.Year))];
                _listaDeInvestimentos.Clear();
                foreach (var item in listaDeInvestimentos)
                    _listaDeInvestimentos.Add(item);

                //Carregar DataGrid de valores.
                listaSaldoTotalInvestimento = [.. RelatorioInvestimentoRepositorio
                    .RelatorioDoSaldoTotalDeInvestimentos(Convert.ToInt32(DateTime.Now.Year))];
                _listaSaldoTotalInvestimento.Clear();
                foreach (var item in listaSaldoTotalInvestimento)
                    _listaSaldoTotalInvestimento.Add(item);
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
            int ano = FiltrarInvestimentoPorAno != null
                ? Convert.ToInt32(FiltrarInvestimentoPorAno.PesquisarAno)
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
            InvestimentoModel.Id = 0;
            InvestimentoModel.Valor = "";

            var listaDeInvestimentos = new ObservableCollection<Investimento>(InvestimentoRepositorio
                .ObterInvestimentoPorAno(InvestimentoModel.Data.Year));
            _listaDeInvestimentos.Clear();
            foreach (var item in listaDeInvestimentos)
                _listaDeInvestimentos.Add(item);

            var listaSaldoTotalInvestimento = new ObservableCollection<Meses>(RelatorioInvestimentoRepositorio
                .RelatorioDoSaldoTotalDeInvestimentos(Convert.ToInt32(DateTime.Now.Year)));
            _listaSaldoTotalInvestimento.Clear();
            foreach (var item in listaSaldoTotalInvestimento)
                _listaSaldoTotalInvestimento.Add(item);

            SaldoDaCarteiraPoupancaEInvestimentos();
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    public override void Dispose()
    {
        _listaDeInvestimentos.Clear();
        _listaSaldoTotalInvestimento.Clear();
        base.Dispose();
    }
}

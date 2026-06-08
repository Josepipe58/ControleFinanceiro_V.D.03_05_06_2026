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
    public CategoriaRepositorio _categoriaRepositorio = new();
    public AnoRepositorio _anoRepositorio = new();

    public AnoModel AnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public InvestimentoModel InvestimentoModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();
    public List<string> OperacoesInvestimento { get; } = ListaTiposOperacoes.ListaOperacoesInvestimento();

    private readonly ObservableCollection<Investimento> _listaDeInvestimentos = [];
    public ReadOnlyObservableCollection<Investimento> ListaDeInvestimentos { get; } 
    
    private readonly ObservableCollection<Meses> _listaSaldoTotalInvestimento = [];
    public ReadOnlyObservableCollection<Meses> ListaSaldoTotalInvestimento { get; }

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

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];

        //Carregar ComboBox de Categorias.
        var listadecategorias = _categoriaRepositorio.ObterListaDeTodos()?.Where(x => x.FiltrarCategoriaId == 4).ToList();
        CategoriaModel.ListaDeCategorias = listadecategorias != null ? new ObservableCollection<Categoria>(listadecategorias) : [];
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de Subcategorias.
    private void ObterListaDeSubcategorias()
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
                    .ObterInvestimentoPorAno(Convert.ToInt32(FiltrarInvestimentoPorAno.AnoDoCadastro)) ?? [] ];
                _listaDeInvestimentos.Clear();
                foreach (var item in listaDeInvestimentos)
                    _listaDeInvestimentos.Add(item);

                //Carregar DataGrid de valores
                listaSaldoTotalInvestimento = [.. RelatorioInvestimentoRepositorio
                    .RelatorioDoSaldoTotalDeInvestimentos(Convert.ToInt32(FiltrarInvestimentoPorAno.AnoDoCadastro)) 
                    ?? new ObservableCollection<Meses>()];
                _listaSaldoTotalInvestimento.Clear();
                foreach (var item in listaSaldoTotalInvestimento)
                    _listaSaldoTotalInvestimento.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDeInvestimentos = [.. InvestimentoRepositorio.ObterInvestimentoPorAno(Convert.ToInt32(DateTime.Now.Year)) ?? [] ];
                _listaDeInvestimentos.Clear();
                foreach (var item in listaDeInvestimentos)
                    _listaDeInvestimentos.Add(item);

                //Carregar DataGrid de valores.
                listaSaldoTotalInvestimento = [.. RelatorioInvestimentoRepositorio
                    .RelatorioDoSaldoTotalDeInvestimentos(Convert.ToInt32(DateTime.Now.Year)) ?? new ObservableCollection<Meses>()];
                _listaSaldoTotalInvestimento.Clear();
                foreach (var item in listaSaldoTotalInvestimento)
                    _listaSaldoTotalInvestimento.Add(item);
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
                .ObterSaldoDaCarteira(Convert.ToInt32(FiltrarInvestimentoPorAno.AnoDoCadastro));

            //Saldo da Poupança
            SaldoFinanceiroModel.SaldoDaPoupanca = SaldoFinanceiroRepositorio
                .ObterSaldoDaPoupanca(Convert.ToInt32(FiltrarInvestimentoPorAno.AnoDoCadastro));

            //Saldo de Investimentos 
            SaldoFinanceiroModel.SaldoDeInvestimento = SaldoFinanceiroRepositorio
                .ObterSaldoDeInvestimento(Convert.ToInt32(FiltrarInvestimentoPorAno.AnoDoCadastro));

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
        InvestimentoModel.Id = 0;
        InvestimentoModel.Valor = "";

        var listaDeInvestimentos = new ObservableCollection<Investimento>(InvestimentoRepositorio
            .ObterInvestimentoPorAno(InvestimentoModel.Data.Year) ?? []);
        _listaDeInvestimentos.Clear();
        foreach (var item in listaDeInvestimentos)
            _listaDeInvestimentos.Add(item);

        var listaSaldoTotalInvestimento = new ObservableCollection<Meses>(RelatorioInvestimentoRepositorio
            .RelatorioDoSaldoTotalDeInvestimentos(Convert.ToInt32(DateTime.Now.Year)) ?? new ObservableCollection<Meses>());
        _listaSaldoTotalInvestimento.Clear();
        foreach (var item in listaSaldoTotalInvestimento)
            _listaSaldoTotalInvestimento.Add(item);

        SaldoDaCarteiraPoupancaEInvestimentos();
    }
}

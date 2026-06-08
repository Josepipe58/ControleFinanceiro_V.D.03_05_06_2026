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

namespace AppFinanceiro.ExibirDados.ViewModels.Receitas;

public partial class ReceitaViewModel : ViewModelBase
{
    public CategoriaRepositorio _categoriaRepositorio = new();
    public AnoRepositorio _anoRepositorio = new();

    public AnoModel AnoModel { get; set; } = new();
    public CategoriaModel CategoriaModel { get; set; } = new();
    public SubcategoriaModel SubcategoriaModel { get; set; } = new();
    public ReceitaModel ReceitaModel { get; set; } = new();
    public SaldoFinanceiroModel SaldoFinanceiroModel { get; set; } = new();
    public List<string> OperacoesReceita { get; } = ListaTiposOperacoes.ListaOperacoesDeReceita();

    private readonly ObservableCollection<Receita> _listaDeReceitas = [];
    public ReadOnlyObservableCollection<Receita> ListaDeReceitas { get; }

    private readonly ObservableCollection<Meses> _listaDeBeneficiosDoINSS = [];
    public ReadOnlyObservableCollection<Meses> ListaDeBeneficiosDoINSS { get; }

    private Ano _filtrarReceitaPorAno;
    public Ano FiltrarReceitaPorAno
    {
        get => _filtrarReceitaPorAno;
        set
        {
            if (_filtrarReceitaPorAno != value)
            {
                _filtrarReceitaPorAno = value;
                OnPropertyChanged(nameof(FiltrarReceitaPorAno));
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

    public ReceitaViewModel()
    {
        // Carregar DataGrid de receitas.
        ListaDeReceitas = new ReadOnlyObservableCollection<Receita>(_listaDeReceitas);

        //Carregar DataGrid de valores.
        ListaDeBeneficiosDoINSS = new ReadOnlyObservableCollection<Meses>(_listaDeBeneficiosDoINSS);

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];

        //Carregar ComboBox de Categorias.
        var listadecategorias = _categoriaRepositorio.ObterListaDeTodos()?.Where(x => x.FiltrarCategoriaId == 3).ToList();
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
            var listaDeReceitas = new ObservableCollection<Receita>();
            var listaDeBeneficiosDoINSS = new ObservableCollection<Meses>();
            if (FiltrarReceitaPorAno != null)
            {
                //Carregar DataGrid de dados.
                listaDeReceitas = [.. ReceitaRepositorio.ObterReceitaPorAno(Convert.ToInt32(FiltrarReceitaPorAno.AnoDoCadastro)) ?? []];
                _listaDeReceitas.Clear();
                foreach (var item in listaDeReceitas)
                    _listaDeReceitas.Add(item);

                //Carregar DataGrid de valores.
                listaDeBeneficiosDoINSS = [.. RelatorioReceitasRepositorio
                    .RelatorioDeBenefíciosDoINSS(Convert.ToInt32(FiltrarReceitaPorAno.AnoDoCadastro))
                    ?? new ObservableCollection<Meses>()];
                _listaDeBeneficiosDoINSS.Clear();
                foreach (var item in listaDeBeneficiosDoINSS)
                    _listaDeBeneficiosDoINSS.Add(item);
            }
            else
            {
                //Carregar DataGrid de dados.
                listaDeReceitas = [.. ReceitaRepositorio.ObterReceitaPorAno(Convert.ToInt32(DateTime.Now.Year)) ?? []];
                _listaDeReceitas.Clear();
                foreach (var item in listaDeReceitas)
                    _listaDeReceitas.Add(item);

                //Carregar DataGrid de valores.
                listaDeBeneficiosDoINSS = [.. RelatorioReceitasRepositorio.RelatorioDeBenefíciosDoINSS(Convert.ToInt32(DateTime.Now.Year))
                    ?? new ObservableCollection<Meses>()];
                _listaDeBeneficiosDoINSS.Clear();
                foreach (var item in listaDeBeneficiosDoINSS)
                    _listaDeBeneficiosDoINSS.Add(item);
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
                .ObterSaldoDaCarteira(Convert.ToInt32(FiltrarReceitaPorAno.AnoDoCadastro));

            //Saldo da Poupança
            SaldoFinanceiroModel.SaldoDaPoupanca = SaldoFinanceiroRepositorio
                .ObterSaldoDaPoupanca(Convert.ToInt32(FiltrarReceitaPorAno.AnoDoCadastro));

            //Saldo de Investimentos 
            SaldoFinanceiroModel.SaldoDeInvestimento = SaldoFinanceiroRepositorio
                .ObterSaldoDeInvestimento(Convert.ToInt32(FiltrarReceitaPorAno.AnoDoCadastro));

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
        ReceitaModel.Id = 0;
        ReceitaModel.Valor = "";

        var listaDeReceitas = new ObservableCollection<Receita>(ReceitaRepositorio.ObterReceitaPorAno(ReceitaModel.Data.Year) ?? []);
        _listaDeReceitas.Clear();
        foreach (var item in listaDeReceitas)
            _listaDeReceitas.Add(item);

        var listaDeBeneficiosDoINSS = new ObservableCollection<Meses>(RelatorioReceitasRepositorio
            .RelatorioDeBenefíciosDoINSS(Convert.ToInt32(DateTime.Now.Year))
            ?? new ObservableCollection<Meses>());
        _listaDeBeneficiosDoINSS.Clear();
        foreach (var item in listaDeBeneficiosDoINSS)
            _listaDeBeneficiosDoINSS.Add(item);

        SaldoDaCarteiraPoupancaEInvestimentos();
    }
}

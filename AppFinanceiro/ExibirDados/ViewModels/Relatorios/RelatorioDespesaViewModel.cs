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

public class RelatorioDespesaViewModel : ViewModelBase
{
    public AnoModel AnoModel { get; set; } = new();
    
    private readonly ObservableCollection<Meses> _listaDeDespesasGerais = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasGerais { get; }
    
    private readonly ObservableCollection<Meses> _listaDeDespesasNormais = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasNormais { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasExtras = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasExtras { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasDeCaridade = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasDeCaridade { get; }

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

                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    RelatoriosDeDespesas();
                });
            }
        }
    }

    public RelatorioDespesaViewModel()
    {
        // Inicialize coleções para evitar NRE(NullReferenceException => Exceção de referência nula).
        //Carregar DataGrid das Despesas Gerais.
        ListaDeDespesasGerais = new ReadOnlyObservableCollection<Meses>(_listaDeDespesasGerais);

        //Carregar DataGrid das Despesas Normais.
        ListaDeDespesasNormais = new ReadOnlyObservableCollection<Meses>(_listaDeDespesasNormais);

        //Carregar DataGrid das Despesas Extra.
        ListaDeDespesasExtras = new ReadOnlyObservableCollection<Meses>(_listaDeDespesasExtras);

        //Carregar DataGrid das Despesas de Caridade.
        ListaDeDespesasDeCaridade = new ReadOnlyObservableCollection<Meses>(_listaDeDespesasDeCaridade);

        //Carregar ComboBox de Anos.
        var listaDeAnos = AnoRepositorio.ObterListaDeAnos().ToList();
        AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];
    }
    
    public void RelatoriosDeDespesas()
    {
        try
        {
            int anoSelecionado = 0;
            if (!string.IsNullOrEmpty(AnoModel.AnoDoCadastro)) 
                anoSelecionado = Convert.ToInt32(AnoModel.AnoDoCadastro);

            //Despesas Gerais.
            // Recebe resultado do repositório e atualiza a coleção existente
            var listaDespesasGerais = RelatorioDespesaRepositorio.RelatorioDeDespesasGerais(anoSelecionado) ?? [];

            //Use o Clear/Add para atualizar itens em vez de trocar a instância (mantém bindings estáveis)
            _listaDeDespesasGerais.Clear();
            foreach (var item in listaDespesasGerais)
                _listaDeDespesasGerais.Add(item);

            //Despesas Normais.
            var listaDespesasNormais = RelatorioDespesaRepositorio.RelatorioDeDespesasNormais(anoSelecionado) ?? [];

            _listaDeDespesasNormais.Clear();
            foreach (var item in listaDespesasNormais)
                _listaDeDespesasNormais.Add(item);

            //Despesas Extra.
            var listaDeDespesasExtras = RelatorioDespesaRepositorio.RelatorioDeDespesasExtras(anoSelecionado) ?? [];

            _listaDeDespesasExtras.Clear();
            foreach (var item in listaDeDespesasExtras)
                _listaDeDespesasExtras.Add(item);

            //Despesas de Caridade.
            var listaDeDespesasDeCaridade = RelatorioDespesaRepositorio.RelatorioDeDespesasDeCaridade(anoSelecionado) ?? [];

            _listaDeDespesasDeCaridade.Clear();
            foreach (var item in listaDeDespesasDeCaridade)
                _listaDeDespesasDeCaridade.Add(item);
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatoriosDeDespesas";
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
                    RelatoriosDeDespesas();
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

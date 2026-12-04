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
    public FiltrarAnoModel FiltrarAnoModel { get; set; } = new();
    
    private readonly ObservableCollection<Meses> _listaDeDespesasGerais = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasGerais { get; }
    
    private readonly ObservableCollection<Meses> _listaDeDespesasNormais = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasNormais { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasExtras = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasExtras { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasDeCaridade = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasDeCaridade { get; }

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
                FiltrarDespesaPorAno = anoPadrao;
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }
    
    public void RelatoriosDeDespesas()
    {
        try
        {
            int anoSelecionado = 0;
            if (FiltrarAnoModel.PesquisarAno > 0) 
                anoSelecionado = Convert.ToInt32(FiltrarAnoModel.PesquisarAno);

            //Despesas Gerais.
            // Recebe resultado do repositório e atualiza a coleção existente            
            var listaDespesasGerais = RelatorioDespesaRepositorio.RelatorioDeDespesasGerais(anoSelecionado);

            //Use o Clear/Add para atualizar itens em vez de trocar a instância (mantém bindings estáveis)
            _listaDeDespesasGerais.Clear();
            foreach (var item in listaDespesasGerais)
                _listaDeDespesasGerais.Add(item);

            //Despesas Normais.
            var listaDespesasNormais = RelatorioDespesaRepositorio.RelatorioDeDespesasNormais(anoSelecionado);

            _listaDeDespesasNormais.Clear();
            foreach (var item in listaDespesasNormais)
                _listaDeDespesasNormais.Add(item);

            //Despesas Extra.
            var listaDeDespesasExtras = RelatorioDespesaRepositorio.RelatorioDeDespesasExtras(anoSelecionado);

            _listaDeDespesasExtras.Clear();
            foreach (var item in listaDeDespesasExtras)
                _listaDeDespesasExtras.Add(item);

            //Despesas de Caridade.
            var listaDeDespesasDeCaridade = RelatorioDespesaRepositorio.RelatorioDeDespesasDeCaridade(anoSelecionado);

            _listaDeDespesasDeCaridade.Clear();
            foreach (var item in listaDeDespesasDeCaridade)
                _listaDeDespesasDeCaridade.Add(item);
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
                    RelatoriosDeDespesas();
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
        _listaDeDespesasGerais.Clear();
        _listaDeDespesasNormais.Clear();
        _listaDeDespesasExtras.Clear();
        _listaDeDespesasDeCaridade.Clear();
        base.Dispose();
    }
}

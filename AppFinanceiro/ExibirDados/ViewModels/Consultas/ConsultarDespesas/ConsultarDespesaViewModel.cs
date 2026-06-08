using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Categorias;
using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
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
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;
using System.Collections.ObjectModel;
using System.Windows;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.ConsultarDespesas;

public partial class ConsultarDespesaViewModel : ViewModelBase
{
    public string _categoria, _subcategoria = string.Empty;

    public CategoriaDespesaRepositorio _categoriaDespesaRepositorio = new();
    public AnoRepositorio _anoRepositorio = new();

    public AnoModel AnoModel { get; set; } = new();
    public CategoriaDespesaModel CategoriaDespesaModel { get; set; } = new();
    public SubcategoriaDespesaModel SubcategoriaDespesaModel { get; set; } = new();
    public ConsultarDespesaModel ConsultarDespesaModel { get; set; } = new();

    private readonly ObservableCollection<Despesa> _listaDeDespesas = [];
    public ReadOnlyObservableCollection<Despesa> ListaDeDespesas { get; }

    private readonly ObservableCollection<Meses> _listaDeDespesasValores = [];
    public ReadOnlyObservableCollection<Meses> ListaDeDespesasValores { get; }

    private string _mesSelecionado;
    public string MesSelecionado
    {
        get => _mesSelecionado;
        set
        {
            if (_mesSelecionado != value)
            {
                _mesSelecionado = value;
                OnPropertyChanged(nameof(MesSelecionado));

                // Aguarde o binding ser atualizado antes de chamar os métodos.
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ConsultasDeDespesas();
                });
            }
        }
    }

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
                    ConsultasDeDespesas();
                });
            }
        }
    }

    //Propriedade do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de Subcategorias.
    private CategoriaDespesa _categoriaDespesaSelecionada;
    public CategoriaDespesa CategoriaDespesaSelecionada
    {
        get => _categoriaDespesaSelecionada;
        set
        {
            if (_categoriaDespesaSelecionada != value)
            {
                _categoriaDespesaSelecionada = value;
                OnPropertyChanged(nameof(CategoriaDespesaSelecionada));

                //Aguarde o binding ser atualizado antes de chamar os métodos.
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ObterListaDeSubcategorias();
                });
            }
        }
    }

    private readonly SubcategoriaDespesa _subcategoriaDespesaSelecionada = new();
    public SubcategoriaDespesa SubcategoriaDespesaSelecionada
    {
        get => _subcategoriaDespesaSelecionada;
        set
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                ConsultasDeDespesas();
            });
        }
    }

    public ConsultarDespesaViewModel()
    {
        //Carregar DataGrid de consultar despesas.
        ListaDeDespesas = new ReadOnlyObservableCollection<Despesa>(_listaDeDespesas);

        //Carregar DataGrid de consultar valores de despesas.
        ListaDeDespesasValores = new ReadOnlyObservableCollection<Meses>(_listaDeDespesasValores);

        ObterListas();
        ConsultasDeDespesas();
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de SubCategorias.
    private void ObterListaDeSubcategorias()
    {
        if (CategoriaDespesaSelecionada != null)
        {
            SubcategoriaDespesaModel.ListaDeSubcategoriasDespesa = [.. SubcategoriaDespesaRepositorio
                .ObterSubcategoriasDespesaPorId(CategoriaDespesaSelecionada.Id) ?? []];
            SubcategoriaDespesaModel.IndiceSelecionadoSubcategoria = -1;
            ConsultasDeDespesas();
        }
        else
        {
            SubcategoriaDespesaModel.ListaDeSubcategoriasDespesa = [];
        }
    }

    public void ObterListas()
    {
        try
        {
            //Carregar ComboBox de Anos.
            var listaDeAnos = _anoRepositorio.ObterListaDeTodos().ToList();
            AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];

            ConsultarDespesaModel.IndiceSelecionadoAno = -1;

            //Carregar ComboBox Mês
            ConsultarDespesaModel.ListaDeMeses = [.. ListaMesesStrings.ObterListaDeMeses() ?? []];
            ConsultarDespesaModel.IndiceSelecionadoMes = -1;

            //Carregar ComboBox de Categorias de Despesa.
            CategoriaDespesaModel.ListaDeCategoriasDespesa = [.. _categoriaDespesaRepositorio.ObterListaDeTodos() ?? []];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }

    public void ConsultasDeDespesas()
    {
        try
        {
            var listaDeDespesas = new ObservableCollection<Despesa>();
            var listaDeDespesasValores = new ObservableCollection<Meses>();

            ConsultarDespesaModel.IndiceMes = ConsultarDespesaModel.ListaDeMeses.FindIndex(x => x.Equals(ConsultarDespesaModel.Mes,
                StringComparison.CurrentCultureIgnoreCase)) + 1;

            if (string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas()
                    .Where(d => d.Data.Year == DateTime.Now.Year) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarDespesasGeraisDeTodosOsAnos() ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                ConsultarDespesaModel.LblTitulo = $"Consulta geral de Despesas do ano de {DateTime.Now.Year}.";

                ConsultarDespesaModel.ListaDeMeses = [.. ListaMesesStrings.ObterListaDeMeses() ?? []];
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas()
                    .Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoria(ConsultarDespesaModel.NomeCategoria)
                    ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de todos os anos cadastrados, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.NomeSubcategoria == ConsultarDespesaModel.NomeSubcategoria) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoriaESubcategoria(ConsultarDespesaModel.NomeCategoria,
                ConsultarDespesaModel.NomeSubcategoria) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                _subcategoria = ConsultarDespesaModel.NomeSubcategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de todos os anos cadastrados, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.NomeSubcategoria == ConsultarDespesaModel.NomeSubcategoria && dp.Data.Month == ConsultarDespesaModel.IndiceMes)
                    ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoriaSubcategoriaEMes(ConsultarDespesaModel.NomeCategoria,
                ConsultarDespesaModel.NomeSubcategoria, ConsultarDespesaModel.IndiceMes) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                _subcategoria = ConsultarDespesaModel.NomeSubcategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.NomeSubcategoria == ConsultarDespesaModel.NomeSubcategoria && dp.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro))
                     ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoriaSubcategoriaEAno(ConsultarDespesaModel.NomeCategoria,
                    ConsultarDespesaModel.NomeSubcategoria, Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                _subcategoria = ConsultarDespesaModel.NomeSubcategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, " +
                    $"consulta de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria) &&
                !string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes.ToString()) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.NomeSubcategoria == ConsultarDespesaModel.NomeSubcategoria && dp.Data.Month == ConsultarDespesaModel.IndiceMes
                && dp.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoriaSubcategoriaMesEAno(ConsultarDespesaModel.NomeCategoria,
                    ConsultarDespesaModel.NomeSubcategoria, ConsultarDespesaModel.IndiceMes, Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                _subcategoria = ConsultarDespesaModel.NomeSubcategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de acordo com o ano selecionado.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.Data.Month == ConsultarDespesaModel.IndiceMes && dp.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoriaMesEAno(ConsultarDespesaModel.NomeCategoria,
                    ConsultarDespesaModel.IndiceMes, Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de acordo com o mês e o ano selecionado.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.Data.Month == ConsultarDespesaModel.IndiceMes) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio
                    .ConsultarPorCategoriaEMes(ConsultarDespesaModel.NomeCategoria, ConsultarDespesaModel.IndiceMes) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.NomeCategoria == ConsultarDespesaModel.NomeCategoria
                && dp.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorCategoriaEAno(ConsultarDespesaModel.NomeCategoria,
                Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                _categoria = ConsultarDespesaModel.NomeCategoria;
                ConsultarDespesaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de acordo com o ano selecionado.";
            }
            else if (string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.Data.Month == ConsultarDespesaModel.IndiceMes
                && dp.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorMesEAno(ConsultarDespesaModel.IndiceMes,
                    Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                ConsultarDespesaModel.LblTitulo = "Consulta geral de Despesas, de acordo com o mês e o ano selecionado.";
            }
            else if (string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.Data.Month == ConsultarDespesaModel.IndiceMes)
                    ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorMes(ConsultarDespesaModel.IndiceMes) ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                ConsultarDespesaModel.LblTitulo = "Consulta geral de Despesas, de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarDespesaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarDespesaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeDespesas = [.. ConsultarDespesaRepositorio.ObterListaDeDespesas().Where(dp => dp.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Despesa>()];
                _listaDeDespesas.Clear();
                foreach (var item in listaDeDespesas)
                    _listaDeDespesas.Add(item);

                listaDeDespesasValores = [.. ConsultarDespesaRepositorio.ConsultarPorAno(Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Meses>()];
                _listaDeDespesasValores.Clear();
                foreach (var item in listaDeDespesasValores)
                    _listaDeDespesasValores.Add(item);

                ConsultarDespesaModel.LblTitulo = "Consulta geral de Despesas, de acordo com o ano selecionado.";
            }
            else
            {
                MessageBox.Show("Não foi possível fazer nenhum tipo de consulta de Despesas.", "Mensagem de Erro!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultasDeDespesas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }
}

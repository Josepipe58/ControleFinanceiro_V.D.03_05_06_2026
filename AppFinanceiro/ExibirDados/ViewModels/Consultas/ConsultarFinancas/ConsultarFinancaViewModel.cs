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

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.ConsultarFinancas;

public partial class ConsultarFinancaViewModel : ViewModelBase
{
    public string _categoria, _subcategoria = string.Empty;
    public CategoriaFinancaRepositorio _categoriaFinancaRepositorio = new();
    public AnoRepositorio _anoRepositorio = new();

    public AnoModel AnoModel { get; set; } = new();
    public CategoriaFinancaModel CategoriaFinancaModel { get; set; } = new();
    public SubcategoriaFinancaModel SubcategoriaFinancaModel { get; set; } = new();
    public ConsultarFinancaModel ConsultarFinancaModel { get; set; } = new();

    private readonly ObservableCollection<Poupanca> _listaDeFinancas = [];
    public ReadOnlyObservableCollection<Poupanca> ListaDeFinancas { get; }

    private readonly ObservableCollection<Meses> _listaDeFinancasValores = [];
    public ReadOnlyObservableCollection<Meses> ListaDeFinancasValores { get; }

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

                // Aguarde o binding ser atualizado antes de chamar os métodos
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ConsultasDeFinancas();
                });
            }
        }
    }

    private Ano _filtrarFinancaPorAno;
    public Ano FiltrarFinancaPorAno
    {
        get => _filtrarFinancaPorAno;
        set
        {
            if (_filtrarFinancaPorAno != value)
            {
                _filtrarFinancaPorAno = value;
                OnPropertyChanged(nameof(FiltrarFinancaPorAno));

                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ConsultasDeFinancas();
                });
            }
        }
    }

    //Propriedade do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de Subcategorias.
    private CategoriaFinanca _categoriaFinancaSelecionada;
    public CategoriaFinanca CategoriaFinancaSelecionada
    {
        get => _categoriaFinancaSelecionada;
        set
        {
            if (_categoriaFinancaSelecionada != value)
            {
                _categoriaFinancaSelecionada = value;
                OnPropertyChanged(nameof(CategoriaFinancaSelecionada));

                // Aguarde o binding ser atualizado antes de chamar os métodos
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ObterListaDeSubcategorias();
                });
            }
        }
    }

    private readonly SubcategoriaFinanca _subcategoriaFinancaSelecionada = new();
    public SubcategoriaFinanca SubcategoriaFinancaSelecionada
    {
        get => _subcategoriaFinancaSelecionada;
        set
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                ConsultasDeFinancas();
            });
        }
    }

    public ConsultarFinancaViewModel()
    {
        //Carregar DataGrid de consultar finanças.
        ListaDeFinancas = new ReadOnlyObservableCollection<Poupanca>(_listaDeFinancas);

        //Carregar DataGrid de consultar valores de finanças.
        ListaDeFinancasValores = new ReadOnlyObservableCollection<Meses>(_listaDeFinancasValores);

        ObterListas();
        ConsultasDeFinancas();
    }

    //Método do evento: "SelectionChanged" entre o ComboBox de Categorias e o ComboBox de SubCategorias.
    private void ObterListaDeSubcategorias()
    {
        if (CategoriaFinancaSelecionada != null)
        {
            SubcategoriaFinancaModel.ListaDeSubcategoriasFinanca = [.. SubcategoriaFinancaRepositorio
                .ObterSubcategoriasFinancaPorId(CategoriaFinancaSelecionada.Id) ?? []];
            SubcategoriaFinancaModel.IndiceSelecionadoSubcategoria = -1;
            ConsultasDeFinancas();
        }
        else
        {
            SubcategoriaFinancaModel.ListaDeSubcategoriasFinanca = [];
        }
    }

    public void ObterListas()
    {
        try
        {
            //Carregar ComboBox de Anos.
            var listaDeAnos = _anoRepositorio.ObterListaDeTodos().ToList();
            AnoModel.ListaDeAnos = listaDeAnos != null ? new ObservableCollection<Ano>(listaDeAnos) : [];
            ConsultarFinancaModel.IndiceSelecionadoAno = -1;

            //Carregar ComboBox Mês.
            ConsultarFinancaModel.ListaDeMeses = [.. ListaMesesStrings.ObterListaDeMeses() ?? []];
            ConsultarFinancaModel.IndiceSelecionadoMes = -1;

            //Carregar ComboBox de Categorias de Finança.
            CategoriaFinancaModel.ListaDeCategoriasFinanca = [.. _categoriaFinancaRepositorio.ObterListaDeTodos() ?? []];
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }

    public void ConsultasDeFinancas()
    {
        try
        {
            var listaDeFinancas = new ObservableCollection<Poupanca>();
            var listaDeFinancasValores = new ObservableCollection<Meses>();

            ConsultarFinancaModel.IndiceMes = ConsultarFinancaModel.ListaDeMeses.FindIndex(x => x.Equals(ConsultarFinancaModel.Mes,
                StringComparison.CurrentCultureIgnoreCase)) + 1;

            if (string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.Data.Year == DateTime.Now.Year)
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarSaldoTotalDaPoupancaReceitasEInvestimentos(DateTime.Now.Year)
                    ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                ConsultarFinancaModel.LblTitulo = $"Consulta geral de Financas, a partir do ano de {DateTime.Now.Year}.";

                ConsultarFinancaModel.ListaDeMeses = [.. ListaMesesStrings.ObterListaDeMeses() ?? []];
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria)
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoria(ConsultarFinancaModel.NomeCategoria)
                    ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de todos os anos cadastrados, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria
                && f.NomeSubcategoria == ConsultarFinancaModel.NomeSubcategoria) ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaESubcategoria(ConsultarFinancaModel.NomeCategoria,
                ConsultarFinancaModel.NomeSubcategoria) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                _subcategoria = ConsultarFinancaModel.NomeSubcategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de todos os anos cadastrados, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria
                && f.NomeSubcategoria == ConsultarFinancaModel.NomeSubcategoria && f.Data.Month == ConsultarFinancaModel.IndiceMes)
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaSubcategoriaEMes(ConsultarFinancaModel.NomeCategoria,
                ConsultarFinancaModel.NomeSubcategoria, ConsultarFinancaModel.IndiceMes) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                _subcategoria = ConsultarFinancaModel.NomeSubcategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria
                && f.NomeSubcategoria == ConsultarFinancaModel.NomeSubcategoria && f.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaSubcategoriaEAno(ConsultarFinancaModel.NomeCategoria,
                    ConsultarFinancaModel.NomeSubcategoria, Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                _subcategoria = ConsultarFinancaModel.NomeSubcategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria) &&
                !string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes.ToString()) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria &&
                f.NomeSubcategoria == ConsultarFinancaModel.NomeSubcategoria && f.Data.Month == ConsultarFinancaModel.IndiceMes
                && f.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaSubcategoriaMesEAno(ConsultarFinancaModel.NomeCategoria,
                ConsultarFinancaModel.NomeSubcategoria, ConsultarFinancaModel.IndiceMes, Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                _subcategoria = ConsultarFinancaModel.NomeSubcategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria} - {_subcategoria}, consulta de acordo com o ano selecionado.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria
                && f.Data.Month == ConsultarFinancaModel.IndiceMes && f.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaMesEAno(ConsultarFinancaModel.NomeCategoria,
                    ConsultarFinancaModel.IndiceMes, Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de acordo com o mês e o ano selecionado.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria
                && f.Data.Month == ConsultarFinancaModel.IndiceMes) ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaEMes(ConsultarFinancaModel.NomeCategoria,
                    ConsultarFinancaModel.IndiceMes) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (!string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.NomeCategoria == ConsultarFinancaModel.NomeCategoria
                && f.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorCategoriaEAno(ConsultarFinancaModel.NomeCategoria,
                Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                _categoria = ConsultarFinancaModel.NomeCategoria;
                ConsultarFinancaModel.LblTitulo = $"Tipo de Consulta: {_categoria}, consulta de acordo com o ano selecionado.";
            }
            else if (string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas().Where(f => f.Data.Month == ConsultarFinancaModel.IndiceMes
                && f.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorMesEAno(ConsultarFinancaModel.IndiceMes,
                    Convert.ToInt32(AnoModel.AnoDoCadastro)) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                ConsultarFinancaModel.LblTitulo = "Consulta geral de Financas, de acordo com o mês e o ano selecionado.";
            }
            else if (string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && !string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas() .Where(f => f.Data.Month == ConsultarFinancaModel.IndiceMes)
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarPorMes(ConsultarFinancaModel.IndiceMes) ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                ConsultarFinancaModel.LblTitulo = "Consulta geral de Financas, de acordo com o mês selecionado, a partir do ano de 2025.";
            }
            else if (string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeCategoria) && string.IsNullOrWhiteSpace(ConsultarFinancaModel.NomeSubcategoria)
                && string.IsNullOrWhiteSpace(ConsultarFinancaModel.Mes) && !string.IsNullOrWhiteSpace(AnoModel.AnoDoCadastro))
            {
                listaDeFinancas = [.. ConsultarFinancaRepositorio.ObterListaDeFinancas() .Where(f => f.Data.Year == Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Poupanca>()];
                _listaDeFinancas.Clear();
                foreach (var item in listaDeFinancas)
                    _listaDeFinancas.Add(item);

                listaDeFinancasValores = [.. ConsultarFinancaRepositorio.ConsultarSaldoTotalDaPoupancaReceitasEInvestimentos(Convert.ToInt32(AnoModel.AnoDoCadastro))
                    ?? new ObservableCollection<Meses>()];
                _listaDeFinancasValores.Clear();
                foreach (var item in listaDeFinancasValores)
                    _listaDeFinancasValores.Add(item);

                ConsultarFinancaModel.LblTitulo = $"Consulta geral de Financas, de acordo com o ano de {Convert.ToInt32(AnoModel.AnoDoCadastro)}.";
            }
            else
            {
                MessageBox.Show("Não foi possível fazer nenhum tipo de consulta de Financas.", "Mensagem de Erro!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultasDeFinancas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return;
        }
    }
}

using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Listas;
using AppFinanceiro.GerenciarDados.Repositorios;
using AppFinanceiro.GerenciarDados.Repositorios.Consultas;
using AppFinanceiro.GerenciarDados.Repositorios.Relatorios;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.ViewModels.PaginaInicial;

public class PaginaInicialViewModel : ViewModelBase
{
    public PaginaInicialModel PaginaInicialModel { get; set; } = new();
    private readonly SaldoFinanceiroRepositorio _saldoRepositorio = new();
    public FiltrarAnoModel FiltrarAnoModel { get; } = new();
    public SolidColorPaint LegendTextPaint { get; } = new(SKColors.White);
    public SolidColorPaint TooltipTextPaint { get; } = new(SKColors.White);
    public SolidColorPaint TooltipBackgroundPaint { get; } = new(SKColor.Parse("#1C0E49"));
    private FiltrarAno _filtrarPaginaInicialPorAno;

    public FiltrarAno FiltrarPaginaInicialPorAno
    {
        get => _filtrarPaginaInicialPorAno;
        set
        {
            if (_filtrarPaginaInicialPorAno == value)
                return;

            _filtrarPaginaInicialPorAno = value;
            OnPropertyChanged(nameof(FiltrarPaginaInicialPorAno));
            CarregarGraficos();
        }
    }

    public PaginaInicialViewModel()
    {
        try
        {
            var listaDeAnos = FiltrarAnoRepositorio.ObterListaDeAnos().ToList();
            FiltrarAnoModel.ListaDeAnos = new ObservableCollection<FiltrarAno>(listaDeAnos);

            //Prioriza o ano atual; se ele não existir, usa o primeiro ano cadastrado.
            var anoPadrao = FiltrarAnoModel.ListaDeAnos.FirstOrDefault(a => a.PesquisarAno == DateTime.Now.Year)
                ?? FiltrarAnoModel.ListaDeAnos.FirstOrDefault();

            if (anoPadrao != null)
            {
                FiltrarAnoModel.PesquisarAno = anoPadrao.PesquisarAno;
                FiltrarPaginaInicialPorAno = anoPadrao;
            }
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    private void CarregarGraficos()
    {
        try
        {
            int ano = FiltrarPaginaInicialPorAno?.PesquisarAno ?? DateTime.Now.Year;

            var despesas = PaginaInicialRepositorio.ObterDespesasPorCategoria(ano);
            var receitas = PaginaInicialRepositorio.ObterReceitasPorSubcategoria(ano);
            var saldos = PaginaInicialRepositorio.ObterSaldoPorDestino(ano);
            var evolucao = PaginaInicialRepositorio.ObterEvolucaoMensal(ano);

            PaginaInicialModel.SeriesDespesas = CriarSeries(despesas, limiteDeFatias: 8);
            PaginaInicialModel.SeriesReceitas = CriarSeries(receitas, limiteDeFatias: 8, mostrarRotulos: true);
            PaginaInicialModel.SeriesSaldos = CriarSeries(saldos, limiteDeFatias: 3, innerRadius: 48, mostrarRotulos: true);

            //Meses sem movimento depois do último lançamento não entram no gráfico,
            //para a linha não despencar para zero em um mês ainda não fechado.
            int mesesVisiveis = ObterMesesVisiveis(evolucao, ano);
            PaginaInicialModel.SeriesEvolucaoMensal = CriarSeriesEvolucaoMensal(evolucao, mesesVisiveis);
            PaginaInicialModel.EixosEvolucaoMensalX = PaginaInicialModel.CriarEixoX(mesesVisiveis);

            PaginaInicialModel.TemDadosDespesas = despesas.Count > 0;
            PaginaInicialModel.TemDadosReceitas = receitas.Count > 0;
            PaginaInicialModel.TemDadosSaldos = saldos.Count > 0;
            PaginaInicialModel.TemDadosEvolucao = evolucao.Receitas.Any(v => v > 0) || evolucao.Despesas.Any(v => v > 0);

            decimal totalReceitas = evolucao.Receitas.Sum();
            decimal totalDespesas = evolucao.Despesas.Sum();

            PaginaInicialModel.TotalReceitas = Moeda.Formatar(totalReceitas);
            PaginaInicialModel.TotalDespesas = Moeda.Formatar(totalDespesas);
            PaginaInicialModel.SaldoDoAno = Moeda.Formatar(totalReceitas - totalDespesas);
            PaginaInicialModel.SaldoDaCarteira = Moeda.Formatar(_saldoRepositorio.ObterSaldoDaCarteira(ano));
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    private static ISeries[] CriarSeries(IReadOnlyList<ValorPorCategoria> valores, int limiteDeFatias, double innerRadius = 0, bool mostrarRotulos = false)
    {
        var fatias = PrepararFatias(valores, limiteDeFatias);
        if (fatias.Count == 0)
            return [];

        decimal total = fatias.Sum(f => f.Valor);

        return [.. fatias.Select((fatia, indice) =>
        {
            var serie = new PieSeries<double>
            {
                Values = [(double)fatia.Valor],
                Name = fatia.Nome,
                Fill = new SolidColorPaint(ListaDeCores.CoresDasFatias[indice % ListaDeCores.CoresDasFatias.Length]),
                Stroke = new SolidColorPaint(SKColors.Transparent),
                InnerRadius = innerRadius,
                ToolTipLabelFormatter = _ => $"{fatia.Nome}: {Moeda.Formatar(fatia.Valor)}",
            };

            if (mostrarRotulos)
            {
                decimal percentual = total > 0 ? fatia.Valor / total * 100m : 0m;

                //Fatias muito pequenas ficam sem rótulo para não sobrepor os vizinhos.
                if (percentual >= 6m)
                {
                    serie.DataLabelsPaint = new SolidColorPaint(SKColors.White);
                    serie.DataLabelsSize = 11;
                    serie.DataLabelsPosition = PolarLabelsPosition.Middle;
                    serie.DataLabelsFormatter = _ => $"{percentual:0.#}%";
                }
            }

            return (ISeries)serie;
        })];
    }

    private static ISeries[] CriarSeriesEvolucaoMensal(EvolucaoMensal evolucao, int mesesVisiveis)
    {
        var despesas = new ColumnSeries<double>
        {
            Name = "Despesas",
            Values = [.. evolucao.Despesas.Take(mesesVisiveis).Select(v => (double)v)],
            Fill = new SolidColorPaint(SKColor.Parse("#EF114E")),
            Stroke = new SolidColorPaint(SKColor.Parse("#EF114E")),
            MaxBarWidth = 18,
            YToolTipLabelFormatter = p => Moeda.Formatar((decimal)p.Coordinate.PrimaryValue),
        };

        var receitas = new LineSeries<double>
        {
            Name = "Receitas",
            Values = [.. evolucao.Receitas.Take(mesesVisiveis).Select(v => (double)v)],
            Stroke = new SolidColorPaint(SKColor.Parse("#10E63A"), 3),
            Fill = null,
            GeometrySize = 7,
            GeometryStroke = new SolidColorPaint(SKColor.Parse("#10E63A"), 2),
            GeometryFill = new SolidColorPaint(SKColor.Parse("#1C0E49")),
            LineSmoothness = 0.4,
            YToolTipLabelFormatter = p => Moeda.Formatar((decimal)p.Coordinate.PrimaryValue),
        };

        return [despesas, receitas];
    }

    /// <summary>
    /// Anos já encerrados mostram os doze meses; o ano corrente mostra até o
    /// último mês com algum lançamento, evitando meses vazios no fim do gráfico.
    /// </summary>
    private static int ObterMesesVisiveis(EvolucaoMensal evolucao, int ano)
    {
        if (ano < DateTime.Now.Year)
            return 12;

        int ultimoMesComMovimento = 0;
        for (int mes = 0; mes < 12; mes++)
        {
            if (evolucao.Receitas[mes] > 0 || evolucao.Despesas[mes] > 0)
                ultimoMesComMovimento = mes + 1;
        }

        return Math.Max(ultimoMesComMovimento, 1);
    }

    /// <summary>
    /// Mantém as fatias maiores e junta o restante em uma única fatia "Outras",
    /// evitando pizzas com dezenas de fatias ilegíveis.
    /// </summary>
    private static List<ValorPorCategoria> PrepararFatias(
        IReadOnlyList<ValorPorCategoria> valores,
        int limiteDeFatias)
    {
        var ordenadas = valores
            .Where(v => v.Valor > 0)
            .OrderByDescending(v => v.Valor)
            .ToList();

        if (ordenadas.Count <= limiteDeFatias)
            return ordenadas;

        var principais = ordenadas.Take(limiteDeFatias).ToList();
        decimal outras = ordenadas.Skip(limiteDeFatias).Sum(v => v.Valor);

        if (outras > 0)
            principais.Add(new ValorPorCategoria { Nome = "Outras", Valor = outras });

        return principais;
    }
}

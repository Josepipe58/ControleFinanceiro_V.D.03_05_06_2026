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
    private static readonly SKColor[] CoresDasFatias =
    [
        SKColor.Parse("#4ADAEC"),
        SKColor.Parse("#10E63A"),
        SKColor.Parse("#FFC047"),
        SKColor.Parse("#FFFD74"),
        SKColor.Parse("#C50FEF"),
        SKColor.Parse("#E2DD6E"),
        SKColor.Parse("#FBA1AA"),
        SKColor.Parse("#07F3C0"),
        SKColor.Parse("#F7D807"),
        SKColor.Parse("#EF114E"),
        SKColor.Parse("#2330B0"),
        SKColor.Parse("#462AD8"),
    ];

    private readonly SaldoFinanceiroRepositorio _saldoRepositorio = new();

    public FiltrarAnoModel FiltrarAnoModel { get; } = new();

    public SolidColorPaint LegendTextPaint { get; } = new(SKColors.White);
    public SolidColorPaint TooltipTextPaint { get; } = new(SKColors.White);
    public SolidColorPaint TooltipBackgroundPaint { get; } = new(SKColor.Parse("#1C0E49"));

    private ISeries[] _seriesDespesas = [];
    public ISeries[] SeriesDespesas
    {
        get => _seriesDespesas;
        private set
        {
            _seriesDespesas = value;
            OnPropertyChanged(nameof(SeriesDespesas));
        }
    }

    private ISeries[] _seriesReceitas = [];
    public ISeries[] SeriesReceitas
    {
        get => _seriesReceitas;
        private set
        {
            _seriesReceitas = value;
            OnPropertyChanged(nameof(SeriesReceitas));
        }
    }

    private ISeries[] _seriesSaldos = [];
    public ISeries[] SeriesSaldos
    {
        get => _seriesSaldos;
        private set
        {
            _seriesSaldos = value;
            OnPropertyChanged(nameof(SeriesSaldos));
        }
    }

    private ISeries[] _seriesEvolucaoMensal = [];
    public ISeries[] SeriesEvolucaoMensal
    {
        get => _seriesEvolucaoMensal;
        private set
        {
            _seriesEvolucaoMensal = value;
            OnPropertyChanged(nameof(SeriesEvolucaoMensal));
        }
    }

    private Axis[] _eixosEvolucaoMensalX = CriarEixoX(12);
    public Axis[] EixosEvolucaoMensalX
    {
        get => _eixosEvolucaoMensalX;
        private set
        {
            _eixosEvolucaoMensalX = value;
            OnPropertyChanged(nameof(EixosEvolucaoMensalX));
        }
    }

    public Axis[] EixosEvolucaoMensalY { get; } = CriarEixoY();

    private string _totalReceitas = Moeda.Formatar(0m);
    public string TotalReceitas
    {
        get => _totalReceitas;
        private set
        {
            _totalReceitas = value;
            OnPropertyChanged(nameof(TotalReceitas));
        }
    }

    private string _totalDespesas = Moeda.Formatar(0m);
    public string TotalDespesas
    {
        get => _totalDespesas;
        private set
        {
            _totalDespesas = value;
            OnPropertyChanged(nameof(TotalDespesas));
        }
    }

    private string _saldoDoAno = Moeda.Formatar(0m);
    public string SaldoDoAno
    {
        get => _saldoDoAno;
        private set
        {
            _saldoDoAno = value;
            OnPropertyChanged(nameof(SaldoDoAno));
        }
    }

    private string _saldoDaCarteira = Moeda.Formatar(0m);
    public string SaldoDaCarteira
    {
        get => _saldoDaCarteira;
        private set
        {
            _saldoDaCarteira = value;
            OnPropertyChanged(nameof(SaldoDaCarteira));
        }
    }

    private bool _temDadosDespesas;
    public bool TemDadosDespesas
    {
        get => _temDadosDespesas;
        private set
        {
            _temDadosDespesas = value;
            OnPropertyChanged(nameof(TemDadosDespesas));
            OnPropertyChanged(nameof(SemDadosDespesas));
        }
    }
    public bool SemDadosDespesas => !TemDadosDespesas;

    private bool _temDadosReceitas;
    public bool TemDadosReceitas
    {
        get => _temDadosReceitas;
        private set
        {
            _temDadosReceitas = value;
            OnPropertyChanged(nameof(TemDadosReceitas));
            OnPropertyChanged(nameof(SemDadosReceitas));
        }
    }
    public bool SemDadosReceitas => !TemDadosReceitas;

    private bool _temDadosSaldos;
    public bool TemDadosSaldos
    {
        get => _temDadosSaldos;
        private set
        {
            _temDadosSaldos = value;
            OnPropertyChanged(nameof(TemDadosSaldos));
            OnPropertyChanged(nameof(SemDadosSaldos));
        }
    }
    public bool SemDadosSaldos => !TemDadosSaldos;

    private bool _temDadosEvolucao;
    public bool TemDadosEvolucao
    {
        get => _temDadosEvolucao;
        private set
        {
            _temDadosEvolucao = value;
            OnPropertyChanged(nameof(TemDadosEvolucao));
            OnPropertyChanged(nameof(SemDadosEvolucao));
        }
    }
    public bool SemDadosEvolucao => !TemDadosEvolucao;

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

            SeriesDespesas = CriarSeries(despesas, limiteDeFatias: 8);
            SeriesReceitas = CriarSeries(receitas, limiteDeFatias: 8, mostrarRotulos: true);
            SeriesSaldos = CriarSeries(saldos, limiteDeFatias: 3, innerRadius: 48, mostrarRotulos: true);

            //Meses sem movimento depois do último lançamento não entram no gráfico,
            //para a linha não despencar para zero em um mês ainda não fechado.
            int mesesVisiveis = ObterMesesVisiveis(evolucao, ano);
            SeriesEvolucaoMensal = CriarSeriesEvolucaoMensal(evolucao, mesesVisiveis);
            EixosEvolucaoMensalX = CriarEixoX(mesesVisiveis);

            TemDadosDespesas = despesas.Count > 0;
            TemDadosReceitas = receitas.Count > 0;
            TemDadosSaldos = saldos.Count > 0;
            TemDadosEvolucao = evolucao.Receitas.Any(v => v > 0) || evolucao.Despesas.Any(v => v > 0);

            decimal totalReceitas = evolucao.Receitas.Sum();
            decimal totalDespesas = evolucao.Despesas.Sum();

            TotalReceitas = Moeda.Formatar(totalReceitas);
            TotalDespesas = Moeda.Formatar(totalDespesas);
            SaldoDoAno = Moeda.Formatar(totalReceitas - totalDespesas);
            SaldoDaCarteira = Moeda.Formatar(_saldoRepositorio.ObterSaldoDaCarteira(ano));
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
        }
    }

    private static ISeries[] CriarSeries(
        IReadOnlyList<ValorPorCategoria> valores,
        int limiteDeFatias,
        double innerRadius = 0,
        bool mostrarRotulos = false)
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
                Fill = new SolidColorPaint(CoresDasFatias[indice % CoresDasFatias.Length]),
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

    private static Axis[] CriarEixoX(int mesesVisiveis)
    {
        var meses = ListaMesesStrings.ObterListaDeMeses()
            .Select(m => m.Length > 3 ? m[..3] : m)
            .Take(mesesVisiveis)
            .ToArray();

        return
        [
            new Axis
            {
                Labels = meses,
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(SKColors.White),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#22FFFFFF")) { StrokeThickness = 1 },
            }
        ];
    }

    private static Axis[] CriarEixoY()
    {
        return
        [
            new Axis
            {
                TextSize = 11,
                MinLimit = 0,
                LabelsPaint = new SolidColorPaint(SKColors.White),
                Labeler = valor => valor.ToString("N0", Moeda.CulturaBrasil),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#22FFFFFF")) { StrokeThickness = 1 },
            }
        ];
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

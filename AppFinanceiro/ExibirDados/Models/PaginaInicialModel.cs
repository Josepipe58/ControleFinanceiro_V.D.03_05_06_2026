using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Listas;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace AppFinanceiro.ExibirDados.Models;

public class PaginaInicialModel : ViewModelBase
{
    private ISeries[] _seriesDespesas = [];
    public ISeries[] SeriesDespesas
    {
        get => _seriesDespesas;
        set
        {
            _seriesDespesas = value;
            OnPropertyChanged(nameof(SeriesDespesas));
        }
    }

    private ISeries[] _seriesReceitas = [];
    public ISeries[] SeriesReceitas
    {
        get => _seriesReceitas;
        set
        {
            _seriesReceitas = value;
            OnPropertyChanged(nameof(SeriesReceitas));
        }
    }

    private ISeries[] _seriesSaldos = [];
    public ISeries[] SeriesSaldos
    {
        get => _seriesSaldos;
        set
        {
            _seriesSaldos = value;
            OnPropertyChanged(nameof(SeriesSaldos));
        }
    }

    private ISeries[] _seriesEvolucaoMensal = [];
    public ISeries[] SeriesEvolucaoMensal
    {
        get => _seriesEvolucaoMensal;
        set
        {
            _seriesEvolucaoMensal = value;
            OnPropertyChanged(nameof(SeriesEvolucaoMensal));
        }
    }

    private string _totalReceitas = Moeda.Formatar(0m);
    public string TotalReceitas
    {
        get => _totalReceitas;
        set
        {
            _totalReceitas = value;
            OnPropertyChanged(nameof(TotalReceitas));
        }
    }

    private string _totalDespesas = Moeda.Formatar(0m);
    public string TotalDespesas
    {
        get => _totalDespesas;
        set
        {
            _totalDespesas = value;
            OnPropertyChanged(nameof(TotalDespesas));
        }
    }

    private string _saldoDoAno = Moeda.Formatar(0m);
    public string SaldoDoAno
    {
        get => _saldoDoAno;
        set
        {
            _saldoDoAno = value;
            OnPropertyChanged(nameof(SaldoDoAno));
        }
    }

    private string _saldoDaCarteira = Moeda.Formatar(0m);
    public string SaldoDaCarteira
    {
        get => _saldoDaCarteira;
        set
        {
            _saldoDaCarteira = value;
            OnPropertyChanged(nameof(SaldoDaCarteira));
        }
    }

    private bool _temDadosDespesas;
    public bool TemDadosDespesas
    {
        get => _temDadosDespesas;
        set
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
        set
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
        set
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
        set
        {
            _temDadosEvolucao = value;
            OnPropertyChanged(nameof(TemDadosEvolucao));
            OnPropertyChanged(nameof(SemDadosEvolucao));
        }
    }
    public bool SemDadosEvolucao => !TemDadosEvolucao;

    private Axis[] _eixosEvolucaoMensalX = CriarEixoX(12);
    public Axis[] EixosEvolucaoMensalX
    {
        get => _eixosEvolucaoMensalX;
        set
        {
            _eixosEvolucaoMensalX = value;
            OnPropertyChanged(nameof(EixosEvolucaoMensalX));
        }
    }
    public static Axis[] CriarEixoX(int mesesVisiveis)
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
    public Axis[] EixosEvolucaoMensalY { get; } = CriarEixoY();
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
}

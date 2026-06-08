using AppFinanceiro.ExibirDados.Comandos;

namespace AppFinanceiro.ExibirDados.Models.Consultas;

public class SaldoFinanceiroModel : ViewModelBase
{
    private double _saldoDaCarteira;
    public double SaldoDaCarteira
    {
        get => _saldoDaCarteira;
        set
        {
            _saldoDaCarteira = value;
            OnPropertyChanged(nameof(SaldoDaCarteira));
        }
    }

    private double _saldoDaPoupanca;
    public double SaldoDaPoupanca
    {
        get => _saldoDaPoupanca;
        set
        {
            _saldoDaPoupanca = value;
            OnPropertyChanged(nameof(SaldoDaPoupanca));
        }
    }

    private double _saldoDeInvestimento;
    public double SaldoDeInvestimento
    {
        get => _saldoDeInvestimento;
        set
        {
            _saldoDeInvestimento = value;
            OnPropertyChanged(nameof(SaldoDeInvestimento));
        }
    }

    private double _saldoTotal;
    public double SaldoTotal
    {
        get => _saldoTotal;
        set
        {
            _saldoTotal = value;
            OnPropertyChanged(nameof(SaldoTotal));
        }
    }
}

using AppFinanceiro.ExibirDados.Comandos;

namespace AppFinanceiro.ExibirDados.Models.Consultas;

public class SaldoFinanceiroModel : ViewModelBase
{
    private decimal _saldoDaCarteira;
    public decimal SaldoDaCarteira
    {
        get => _saldoDaCarteira;
        set
        {
            _saldoDaCarteira = value;
            OnPropertyChanged(nameof(SaldoDaCarteira));
        }
    }

    private decimal _saldoDaPoupanca;
    public decimal SaldoDaPoupanca
    {
        get => _saldoDaPoupanca;
        set
        {
            _saldoDaPoupanca = value;
            OnPropertyChanged(nameof(SaldoDaPoupanca));
        }
    }

    private decimal _saldoDeInvestimento;
    public decimal SaldoDeInvestimento
    {
        get => _saldoDeInvestimento;
        set
        {
            _saldoDeInvestimento = value;
            OnPropertyChanged(nameof(SaldoDeInvestimento));
        }
    }

    private decimal _saldoTotal;
    public decimal SaldoTotal
    {
        get => _saldoTotal;
        set
        {
            _saldoTotal = value;
            OnPropertyChanged(nameof(SaldoTotal));
        }
    }
}

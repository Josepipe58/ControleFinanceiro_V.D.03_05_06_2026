using AppFinanceiro.ExibirDados.Comandos;

namespace AppFinanceiro.ExibirDados.Models;

public class AposentadoriaModel : ViewModelBase
{
    private int _id;
    public int Id
    {
        get => _id;
        set
        {
            _id = value;
            OnPropertyChanged(nameof(Id));
        }
    }

    private DateTime _data = DateTime.Now;
    public DateTime Data
    {
        get => _data;
        set
        {
            _data = value;
            OnPropertyChanged(nameof(Data));
        }
    }

    private string _indiceDoAumento;
    public string IndiceDoAumento
    {
        get => _indiceDoAumento;
        set
        {
            _indiceDoAumento = value;
            OnPropertyChanged(nameof(IndiceDoAumento));
        }
    }

    private string _valorDoAumento;
    public string ValorDoAumento
    {
        get => _valorDoAumento;
        set
        {
            _valorDoAumento = value;
            OnPropertyChanged(nameof(ValorDoAumento));
        }
    }

    private string _atualizarValor;
    public string AtualizarValor
    {
        get => _atualizarValor;
        set
        {
            _atualizarValor = value;
            OnPropertyChanged(nameof(AtualizarValor));
        }
    }

    private string _valorDoBeneficio;
    public string ValorDoBeneficio
    {
        get => _valorDoBeneficio;
        set
        {
            _valorDoBeneficio = value;
            OnPropertyChanged(nameof(ValorDoBeneficio));
        }
    }

    private string _valorAnoAnterior;
    public string ValorAnoAnterior
    {
        get => _valorAnoAnterior;
        set
        {
            _valorAnoAnterior = value;
            OnPropertyChanged(nameof(ValorAnoAnterior));
        }
    }
}

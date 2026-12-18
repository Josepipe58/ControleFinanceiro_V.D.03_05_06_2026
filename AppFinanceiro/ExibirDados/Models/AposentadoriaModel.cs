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

    private string _indiceAumento;
    public string IndiceAumento
    {
        get => _indiceAumento;
        set
        {
            _indiceAumento = value;
            OnPropertyChanged(nameof(IndiceAumento));
        }
    }

    private string _valorAumento;
    public string ValorAumento
    {
        get => _valorAumento;
        set
        {
            _valorAumento = value;
            OnPropertyChanged(nameof(ValorAumento));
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

    private string _valorBeneficio;
    public string ValorBeneficio
    {
        get => _valorBeneficio;
        set
        {
            _valorBeneficio = value;
            OnPropertyChanged(nameof(ValorBeneficio));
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

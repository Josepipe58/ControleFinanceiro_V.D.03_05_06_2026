using AppFinanceiro.ExibirDados.Comandos;

namespace AppFinanceiro.ExibirDados.Models.Consultas;

public abstract class ConsultasBase : ViewModelBase
{
    private string _nomeCategoria;
    public string NomeCategoria
    {
        get => _nomeCategoria;
        set
        {
            _nomeCategoria = value;
            OnPropertyChanged(nameof(NomeCategoria));
        }
    }

    private string _nomeSubcategoria;
    public string NomeSubcategoria
    {
        get => _nomeSubcategoria;
        set
        {
            _nomeSubcategoria = value;
            OnPropertyChanged(nameof(NomeSubcategoria));
        }
    }

    private string _mes;
    public string Mes
    {
        get => _mes;
        set
        {
            _mes = value;
            OnPropertyChanged(nameof(Mes));
        }
    }

    private string _lblTitulo;
    public string LblTitulo
    {
        get => _lblTitulo;
        set
        {

            if (_lblTitulo != value)
            {
                _lblTitulo = value;
                OnPropertyChanged(nameof(LblTitulo));
            }
        }
    }

    private int _indiceMes = 0;
    public int IndiceMes
    {
        get => _indiceMes;
        set
        {
            if (_indiceMes != value)
            {
                _indiceMes = value;
            }
        }
    }

    private List<string> _listaDeMeses;
    public List<string> ListaDeMeses
    {
        get => _listaDeMeses;
        set
        {
            if (_listaDeMeses != value)
            {
                _listaDeMeses = value;
                OnPropertyChanged(nameof(ListaDeMeses));
            }
        }
    }
}

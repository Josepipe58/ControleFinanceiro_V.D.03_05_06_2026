using AppFinanceiro.ExibirDados.Comandos;

namespace AppFinanceiro.ExibirDados.Models;

public abstract class ModelsBase : ViewModelBase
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

    private string _valor;
    public string Valor
    {
        get => _valor;
        set
        {
            _valor = value;
            OnPropertyChanged(nameof(Valor));
        }
    }

    private string _tipo;
    public string Tipo
    {
        get => _tipo;
        set
        {
            _tipo = value;
            OnPropertyChanged(nameof(Tipo));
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
}

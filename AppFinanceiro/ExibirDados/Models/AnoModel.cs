using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models;

public class AnoModel : ViewModelBase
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

    private string _anoDoCadastro;
    public string AnoDoCadastro
    {
        get => _anoDoCadastro;
        set
        {
            _anoDoCadastro = value;
            OnPropertyChanged(nameof(AnoDoCadastro));
        }
    }

    private ObservableCollection<Ano> _listaDeAnos;
    public ObservableCollection<Ano> ListaDeAnos
    {
        get => _listaDeAnos;
        set
        {
            if (_listaDeAnos != value)
            {
                _listaDeAnos = value;
                OnPropertyChanged(nameof(ListaDeAnos));
            }
        }
    }
}

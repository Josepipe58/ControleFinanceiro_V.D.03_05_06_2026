using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models;

public class FiltrarAnoModel : ViewModelBase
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

    private int _pesquisarAno;
    public int PesquisarAno
    {
        get => _pesquisarAno;
        set
        {
            _pesquisarAno = value;
            OnPropertyChanged(nameof(PesquisarAno));
        }
    }

    private ObservableCollection<FiltrarAno> _listaDeAnos;
    public ObservableCollection<FiltrarAno> ListaDeAnos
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

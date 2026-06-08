using AppFinanceiro.AcessarDados.Entidades.Categorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models.Categorias;

public class CategoriaDespesaModel : CategoriasBase
{
    private ObservableCollection<CategoriaDespesa> _listaDeCategoriasDespesa;
    public ObservableCollection<CategoriaDespesa> ListaDeCategoriasDespesa
    {
        get => _listaDeCategoriasDespesa;
        set
        {
            if (_listaDeCategoriasDespesa != value)
            {
                _listaDeCategoriasDespesa = value;
                OnPropertyChanged(nameof(ListaDeCategoriasDespesa));
            }
        }
    }
}

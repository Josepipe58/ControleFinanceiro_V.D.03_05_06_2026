using AppFinanceiro.AcessarDados.Entidades.Categorias;
using System.Collections.ObjectModel;

namespace AppFinanceiro.ExibirDados.Models.Categorias;

public class CategoriaFinancaModel : CategoriasBase
{
    private ObservableCollection<CategoriaFinanca> _listaDeCategoriasFinanca;
    public ObservableCollection<CategoriaFinanca> ListaDeCategoriasFinanca
    {
        get => _listaDeCategoriasFinanca;
        set
        {
            if (_listaDeCategoriasFinanca != value)
            {
                _listaDeCategoriasFinanca = value;
                OnPropertyChanged(nameof(ListaDeCategoriasFinanca));
            }
        }
    }
}

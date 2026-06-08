using AppFinanceiro.ExibirDados.Comandos;

namespace AppFinanceiro.ExibirDados.Models.Subcategorias;

public abstract class SubcategoriasBase : ViewModelBase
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

    //Essas propriedades são usadas como objeto de transferência ou variáveis.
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

    //Essas propriedades são usadas em consultas, Despesa, Poupança, Receita e Investimento.
    private int _indiceSelecionadoSubcategoria;
    public int IndiceSelecionadoSubcategoria
    {
        get => _indiceSelecionadoSubcategoria;
        set
        {
            if (_indiceSelecionadoSubcategoria != value)
            {
                _indiceSelecionadoSubcategoria = value;
                OnPropertyChanged(nameof(IndiceSelecionadoSubcategoria));
            }
        }
    }
}

using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Views.Menus;

namespace AppFinanceiro.ExibirDados.ViewModels.TelaPrincipal;
public partial class TelaPrincipalViewModel : ViewModelBase
{
    public int _dataAtual;
    public int DataAtual
    {
        get
        {
            return _dataAtual;
        }
        set
        {
            _dataAtual = value;
            OnPropertyChanged(nameof(DataAtual));
        }
    }

    private object _telaControleUsuario;
    public object TelaControleUsuario
    {
        get => _telaControleUsuario;
        set
        {
            _telaControleUsuario = value;
            OnPropertyChanged(nameof(TelaControleUsuario));
        }
    }

    public TelaPrincipalViewModel()
    {
        TelaControleUsuario = new PaginaInicialView();
        DataAtual = DateTime.Now.Year;
    }
}

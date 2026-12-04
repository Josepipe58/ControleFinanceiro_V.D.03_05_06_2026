using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Views.Menus;
using System.Windows;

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
            if (ReferenceEquals(_telaControleUsuario, value))
                return;

            //Libera o ViewModel pertencente à tela anterior. Telas de menu herdam
            //o DataContext principal, por isso a comparação com "this" evita
            //descartar o próprio TelaPrincipalViewModel.
            if (_telaControleUsuario is FrameworkElement telaAnterior &&
                !ReferenceEquals(telaAnterior.DataContext, this) &&
                telaAnterior.DataContext is IDisposable viewModelAnterior)
            {
                viewModelAnterior.Dispose();
            }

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

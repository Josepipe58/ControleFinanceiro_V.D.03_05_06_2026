using AppFinanceiro.ExibirDados.Views.Menus;
using System.Windows;

namespace AppFinanceiro;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        MainWindow = new TelaPrincipalView();
        MainWindow.Show();

        base.OnStartup(e);
    }
}

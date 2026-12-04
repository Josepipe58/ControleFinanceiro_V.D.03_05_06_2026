using AppFinanceiro.ExibirDados.Views.Menus;
using AppFinanceiro.GerenciarDados;
using System.Windows;

namespace AppFinanceiro;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        //Rede de segurança: qualquer exceção não tratada na interface é registrada
        //e exibida de forma amigável, evitando o encerramento silencioso do aplicativo.
        DispatcherUnhandledException += (_, args) =>
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(args.Exception, "Interface");
            args.Handled = true;
        };

        //Exceções fora da thread de interface não podem abrir janela com segurança;
        //ficam registradas no log para diagnóstico.
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                Mensagens.RegistrarErro(ex, "Aplicativo");
        };

        MainWindow = new TelaPrincipalView();
        MainWindow.Show();

        base.OnStartup(e);
    }
}

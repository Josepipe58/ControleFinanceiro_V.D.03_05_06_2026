using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;

namespace AppFinanceiro.GerenciarDados;

public static class Mensagens
{
    //Mensagens de CRUD com Sucesso
    public static void SucessoAoAdicionar(int id)
    {
        MessageBox.Show($"Registro adicionado com sucesso.\nCódigo do registro: {id}",
                   "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void SucessoAoEditar(int id)
    {
        MessageBox.Show($"Registro alterado com sucesso.\nCódigo do registro: {id}",
                     "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void SucessoAoExcluir(int id)
    {
        MessageBox.Show($"Registro excluído com sucesso.\nCódigo do registro: {id}",
                   "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static MessageBoxResult ConfirmarExcluir(int id)
    {
        return MessageBox.Show($"Você tem certeza que deseja excluir esse registro?" +
        $"\nNúmero do Código: {id}", "Cuidado! Atenção!",
        MessageBoxButton.YesNo, MessageBoxImage.Information);
    }

    //Mensagens de CRUD com Erros
    public static void ErroAoAdicionar()
    {
        MessageBox.Show("Atenção!\nO campo Id tem que ser igual a 0 ou vazio.\nOutra opção é clicar no botão Editar ou Excluir." +
                "\nCorrija esses erros, para continuar.", "Atenção!", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void ErroAoEditarOuExcluir()
    {
        MessageBox.Show("Atenção!\nO campo Id tem que ser maior do que 0.\nOutra opção é clicar no botão Adicionar." +
                "\nCorrija esses erros, para continuar.", "Atenção!", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void PreencherCampoVazio()
    {
        MessageBox.Show("Atenção! Existe um ou mais de um campo, que está vazio.\n Corrija esse erro para continuar.",
            "Atenção!", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void ValorInvalido()
    {
        MessageBox.Show("Atenção! O valor informado não é válido.\nUse, por exemplo, 1.234,56.",
            "Atenção!", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    //Erros do Try Catch(Exception)
    public static void ErroDeExcecaoENomeDoMetodo(Exception ex, [CallerMemberName] string _nomeDoMetodo = "")
    {
        RegistrarErroNoArquivo(ex, _nomeDoMetodo);

        MessageBox.Show($"Atenção! Ocorreu um erro inesperado no método: {_nomeDoMetodo}." +
                "\nOs detalhes técnicos foram registrados no arquivo de log do aplicativo.",
                "Mensagem de Erro!", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>
    /// Registra a exceção no log sem exibir mensagem para o usuário.
    /// Use este método em camadas que não devem abrir janelas.
    /// </summary>
    public static void RegistrarErro(Exception ex, [CallerMemberName] string nomeDoMetodo = "")
    {
        RegistrarErroNoArquivo(ex, nomeDoMetodo);
    }

    /// <summary>
    /// Grava os detalhes técnicos da exceção em um arquivo de log local,
    /// evitando expor mensagens internas do sistema para o usuário final.
    /// </summary>
    private static void RegistrarErroNoArquivo(Exception ex, string nomeDoMetodo)
    {
        try
        {
            string pasta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AppFinanceiro",
                "Logs");

            Directory.CreateDirectory(pasta);

            string registro =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {nomeDoMetodo}{Environment.NewLine}" +
                $"{ex}{Environment.NewLine}" +
                new string('-', 80) + Environment.NewLine;

            File.AppendAllText(Path.Combine(pasta, "erros.log"), registro);
        }
        catch (Exception erroDeLog)
        {
            //Se o log falhar, pelo menos mantém os detalhes disponíveis no depurador.
            Debug.WriteLine(erroDeLog);
            Debug.WriteLine(ex);
        }
    }
}

using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.GerenciarDados;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.ConsultarFinancas;

public partial class ConsultarFinancaViewModel// ConsultarFinancaComandos.
{
    private ICommand _comandoAtualizar;
    public ICommand ComandoAtualizar
    {
        get
        {
            _comandoAtualizar ??= new RelayCommand(param =>
            {
                try
                {
                    //Carregar ComboBox de Categorias.
                    CategoriaFinancaModel.ListaDeCategoriasFinanca = [.. _categoriaFinancaRepositorio.ObterListaDeTodos()];

                    MesSelecionado = null;
                    FiltrarFinancaPorAno = null;
                }
                catch (Exception ex)
                {
                    Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
                }
            });
            return _comandoAtualizar;
        }
    }
}

using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.GerenciarDados;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.ConsultarDespesas;

public partial class ConsultarDespesaViewModel// ConsultarDespesaComandos.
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
                    CategoriaDespesaModel.ListaDeCategoriasDespesa = [.. _categoriaDespesaRepositorio.ObterListaDeTodos()];

                    MesSelecionado = null;
                    FiltrarDespesaPorAno = null;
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

using AppFinanceiro.ExibirDados.Comandos;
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
                //Carregar ComboBox de Categorias.
                CategoriaDespesaModel.ListaDeCategoriasDespesa = [.. _categoriaDespesaRepositorio.ObterListaDeTodos() ?? []];

                ConsultarDespesaModel.IndiceSelecionadoMes = -1;
                ConsultarDespesaModel.IndiceSelecionadoAno = -1;
            });
            return _comandoAtualizar;
        }
    }
}

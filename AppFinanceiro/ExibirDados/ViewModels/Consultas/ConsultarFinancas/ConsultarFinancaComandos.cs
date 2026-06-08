using AppFinanceiro.ExibirDados.Comandos;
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
                //Carregar ComboBox de Categorias.
                CategoriaFinancaModel.ListaDeCategoriasFinanca = [.. _categoriaFinancaRepositorio.ObterListaDeTodos() ?? []];

                ConsultarFinancaModel.IndiceSelecionadoMes = -1;
                ConsultarFinancaModel.IndiceSelecionadoAno = -1;
            });
            return _comandoAtualizar;
        }
    }
}

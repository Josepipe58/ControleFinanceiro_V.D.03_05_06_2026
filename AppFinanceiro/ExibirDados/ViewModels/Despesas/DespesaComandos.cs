using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Despesas;

public partial class DespesaViewModel// DespesaComandos
{

    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarDespesa;
    public ICommand ComandoAdicionarDespesa
    {
        get
        {
            _comandoAdicionarDespesa ??= new RelayCommand(param =>
            {
                DespesaModel despesaModel = new();
                despesaModel = DespesaModel;

                if (despesaModel.Id == 0 && !string.IsNullOrEmpty(despesaModel.Valor))
                {
                    try
                    {
                        DespesaRepositorio despesaRepositorio = new();
                        Despesa despesa = new()
                        {
                            NomeCategoria = despesaModel.NomeCategoria,
                            NomeSubcategoria = despesaModel.NomeSubcategoria,
                            Valor = Convert.ToDecimal(despesaModel.Valor.ToString().Replace("R$", "")),
                            Tipo = despesaModel.Tipo,
                            Data = despesaModel.Data,
                        };
                        despesaRepositorio.Adicionar(despesa);
                        Mensagens.SucessoAoAdicionar(despesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (despesaModel.Id > 0 && !string.IsNullOrEmpty(despesaModel.Valor))
                {
                    Mensagens.ErroAoAdicionar();
                    return;
                }
                else
                {
                    Mensagens.PreencherCampoVazio();
                    return;
                }
            });
            return _comandoAdicionarDespesa;
        }
    }

    private ICommand _comandoEditarDespesa;
    public ICommand ComandoEditarDespesa
    {
        get
        {
            _comandoEditarDespesa ??= new RelayCommand(param =>
            {
                DespesaModel despesaModel = new();
                despesaModel = DespesaModel;

                if (despesaModel.Id > 0 && !string.IsNullOrEmpty(despesaModel.Valor))
                {
                    try
                    {
                        DespesaRepositorio despesaRepositorio = new();
                        Despesa despesa = new()
                        {
                            Id = despesaModel.Id,
                            NomeCategoria = despesaModel.NomeCategoria,
                            NomeSubcategoria = despesaModel.NomeSubcategoria,
                            Valor = Convert.ToDecimal(despesaModel.Valor.ToString().Replace("R$", "")),
                            Tipo = despesaModel.Tipo,
                            Data = despesaModel.Data,
                        };
                        despesaRepositorio.Editar(despesa);
                        Mensagens.SucessoAoEditar(despesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (despesaModel.Id == 0 && !string.IsNullOrEmpty(despesaModel.Valor))
                {
                    Mensagens.ErroAoEditarOuExcluir();
                    return;
                }
                else
                {
                    Mensagens.PreencherCampoVazio();
                    return;
                }
            });
            return _comandoEditarDespesa;
        }
    }

    private ICommand _comandoExcluirDespesa;
    public ICommand ComandoExcluirDespesa
    {
        get
        {
            _comandoExcluirDespesa ??= new RelayCommand(param =>
            {
                DespesaModel despesaModel = new();
                despesaModel = DespesaModel;

                if (despesaModel.Id > 0 && !string.IsNullOrEmpty(despesaModel.Valor))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(despesaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        DespesaRepositorio despesaRepositorio = new();
                        Despesa despesa = new()
                        {
                            Id = despesaModel.Id
                        };
                        despesaRepositorio.Excluir(despesa);
                        Mensagens.SucessoAoExcluir(despesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (despesaModel.Id == 0 && !string.IsNullOrEmpty(despesaModel.Valor))
                {
                    Mensagens.ErroAoEditarOuExcluir();
                    return;
                }
                else
                {
                    Mensagens.PreencherCampoVazio();
                    return;
                }
            });
            return _comandoExcluirDespesa;
        }
    }

    private ICommand _comandoAtualizarDespesa;
    public ICommand ComandoAtualizarDespesa
    {
        get
        {
            _comandoAtualizarDespesa ??= new RelayCommand(param =>
            {
                DespesaModel.NomeCategoria = CategoriaModel.ListaDeCategorias[0].NomeCategoria;
                DespesaModel.NomeSubcategoria = SubcategoriaModel.ListaDeSubcategorias[0].NomeSubcategoria;
                DespesaModel.Data = DateTime.Now;
                AnoModel.AnoDoCadastro = DateTime.Now.Year.ToString();
                LimparDados();
            });
            return _comandoAtualizarDespesa;
        }
    }

    private ICommand _comandoDuploClickDespesa;
    public ICommand ComandoDuploClickDespesa
    {
        get
        {
            _comandoDuploClickDespesa ??= new RelayCommand(param =>
            {
                if (param is Despesa despesa)
                {
                    DespesaModel.Id = despesa.Id;
                    DespesaModel.NomeCategoria = despesa.NomeCategoria;
                    DespesaModel.NomeSubcategoria = despesa.NomeSubcategoria;
                    DespesaModel.Valor = despesa.Valor.ToString();
                    DespesaModel.Data = despesa.Data;
                    AnoModel.AnoDoCadastro = despesa.Data.Year.ToString();
                }
            });
            return _comandoDuploClickDespesa;
        }
    }

    //Comando do evento KeyDown ao presssionar a tecla Enter.
    private ICommand _comandoDeFormatarValor;
    public ICommand ComandoDeFormatarValor
    {
        get
        {
            _comandoDeFormatarValor ??= new RelayCommand(param =>
            {
                if (param is KeyEventArgs e && e.Key == Key.Enter)
                {
                    // Obtém o TextBox do sender
                    if (e.OriginalSource is TextBox txt)
                    {
                        if (double.TryParse(txt.Text.ToString().Replace("R$", "").Trim(), out double valorDouble))
                        {
                            txt.Text = string.Format("{0:c}", valorDouble);
                            // Atualiza o valor no ViewModel
                            DespesaModel.Valor = txt.Text;
                        }
                    }
                }
            });
            return _comandoDeFormatarValor;
        }
    }
}

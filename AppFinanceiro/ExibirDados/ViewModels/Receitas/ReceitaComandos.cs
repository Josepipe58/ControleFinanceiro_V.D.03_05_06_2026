using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Receitas;

public partial class ReceitaViewModel // ReceitaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarReceita;
    public ICommand ComandoAdicionarReceita
    {
        get
        {
            _comandoAdicionarReceita ??= new RelayCommand(param =>
            {
                ReceitaModel receitaModel = new();
                receitaModel = ReceitaModel;

                if (receitaModel.Id == 0 && !string.IsNullOrEmpty(receitaModel.Valor))
                {
                    try
                    {
                        ReceitaRepositorio receitaRepositorio = new ReceitaRepositorio();
                        Receita receita = new()
                        {
                            NomeCategoria = receitaModel.NomeCategoria,
                            NomeSubcategoria = receitaModel.NomeSubcategoria,
                            Valor = Convert.ToDecimal(receitaModel.Valor.ToString().Replace("R$", "")),
                            Tipo = receitaModel.Tipo,
                            Data = receitaModel.Data,
                        };
                        receitaRepositorio.Adicionar(receita);
                        Mensagens.SucessoAoAdicionar(receita.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (receitaModel.Id > 0 && !string.IsNullOrEmpty(receitaModel.Valor))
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
            return _comandoAdicionarReceita;
        }
    }

    private ICommand _comandoEditarReceita;
    public ICommand ComandoEditarReceita
    {
        get
        {
            _comandoEditarReceita ??= new RelayCommand(param =>
            {
                ReceitaModel receitaModel = new();
                receitaModel = ReceitaModel;

                if (receitaModel.Id > 0 && !string.IsNullOrEmpty(receitaModel.Valor))
                {
                    try
                    {
                        ReceitaRepositorio receitaRepositorio = new();
                        Receita receita = new()
                        {
                            Id = receitaModel.Id,
                            NomeCategoria = receitaModel.NomeCategoria,
                            NomeSubcategoria = receitaModel.NomeSubcategoria,
                            Valor = Convert.ToDecimal(receitaModel.Valor.ToString().Replace("R$", "")),
                            Tipo = receitaModel.Tipo,
                            Data = receitaModel.Data,
                        };
                        receitaRepositorio.Editar(receita);
                        Mensagens.SucessoAoEditar(receita.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (receitaModel.Id == 0 && !string.IsNullOrEmpty(receitaModel.Valor))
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
            return _comandoEditarReceita;
        }
    }

    private ICommand _comandoExcluirReceita;
    public ICommand ComandoExcluirReceita
    {
        get
        {
            _comandoExcluirReceita ??= new RelayCommand(param =>
            {
                ReceitaModel receitaModel = new();
                receitaModel = ReceitaModel;

                if (receitaModel.Id > 0 && !string.IsNullOrEmpty(receitaModel.Valor))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(receitaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        ReceitaRepositorio receitaRepositorio = new();
                        Receita receita = new()
                        {
                            Id = receitaModel.Id
                        };
                        receitaRepositorio.Excluir(receita);
                        Mensagens.SucessoAoExcluir(receita.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (receitaModel.Id == 0 && !string.IsNullOrEmpty(receitaModel.Valor))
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
            return _comandoExcluirReceita;
        }
    }

    private ICommand _comandoAtualizarReceita;
    public ICommand ComandoAtualizarReceita
    {
        get
        {
            _comandoAtualizarReceita ??= new RelayCommand(param =>
            {
                ReceitaModel.NomeCategoria = CategoriaModel.ListaDeCategorias[0].NomeCategoria;
                ReceitaModel.NomeSubcategoria = SubcategoriaModel.ListaDeSubcategorias[0].NomeSubcategoria;
                ReceitaModel.Data = DateTime.Now;
                AnoModel.AnoDoCadastro = DateTime.Now.Year.ToString();
                LimparDados();
            });
            return _comandoAtualizarReceita;
        }
    }

    private ICommand _comandoDuploClickReceita;
    public ICommand ComandoDuploClickReceita
    {
        get
        {
            _comandoDuploClickReceita ??= new RelayCommand(param =>
            {
                if (param is Receita receita)
                {
                    ReceitaModel.Id = receita.Id;
                    ReceitaModel.NomeCategoria = receita.NomeCategoria;
                    ReceitaModel.NomeSubcategoria = receita.NomeSubcategoria;
                    ReceitaModel.Valor = receita.Valor.ToString();
                    ReceitaModel.Data = receita.Data;
                    ReceitaModel.Tipo = receita.Tipo;
                    AnoModel.AnoDoCadastro = receita.Data.Year.ToString();
                }
            });
            return _comandoDuploClickReceita;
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
                            ReceitaModel.Valor = txt.Text;
                        }
                    }
                }
            });
            return _comandoDeFormatarValor;
        }
    }
}

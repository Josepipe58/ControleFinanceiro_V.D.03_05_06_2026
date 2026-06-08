using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Poupancas;

public partial class PoupancaViewModel //PoupancaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarPoupanca;
    public ICommand ComandoAdicionarPoupanca
    {
        get
        {
            _comandoAdicionarPoupanca ??= new RelayCommand(param =>
            {
                PoupancaModel poupancaModel = new();
                poupancaModel = PoupancaModel;

                if (poupancaModel.Id == 0 && !string.IsNullOrEmpty(poupancaModel.Valor))
                {
                    Poupanca poupanca = new()
                    {
                        NomeCategoria = poupancaModel.NomeCategoria,
                        NomeSubcategoria = poupancaModel.NomeSubcategoria,
                        Valor = Convert.ToDecimal(poupancaModel.Valor.ToString().Replace("R$", "")),
                        Tipo = poupancaModel.Tipo,
                        Data = poupancaModel.Data,
                    };
                    Receita receita = new()
                    {
                        NomeCategoria = poupancaModel.NomeCategoria,
                        NomeSubcategoria = poupancaModel.NomeSubcategoria,
                        Valor = Convert.ToDecimal(poupancaModel.Valor.ToString().Replace("R$", "")),
                        Tipo = poupancaModel.Tipo,
                        Data = poupancaModel.Data,
                    };
                    if (poupancaModel.NomeCategoria == "Renda")
                    {
                        try
                        {
                            PoupancaRepositorio poupancaRepositorio = new();
                            ReceitaRepositorio receitaRepositorio = new();
                            if (poupancaModel.NomeCategoria == "Renda")//Não mudar esses dois ifs senão dá erro.
                                receitaRepositorio.Adicionar(receita);
                            if (poupancaModel.NomeCategoria == "Renda")
                                poupancaRepositorio.Adicionar(poupanca);

                            MessageBox.Show("O registro de Receita foi adicionado com sucesso. Código do registro: " + receita.Id + "\n" +
                               "O registro de Poupança foi adicionado com sucesso.Código do registro: " + poupanca.Id, "Aviso",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                            LimparDados();
                        }
                        catch (Exception ex)
                        {
                            Mensagens.NomeDoMetodo = "Adicionar";
                            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                        }
                    }
                    else
                    {
                        try
                        {
                            PoupancaRepositorio poupancaRepositorio = new();
                            poupancaRepositorio.Adicionar(poupanca);
                            Mensagens.SucessoAoAdicionar(poupanca.Id);
                            LimparDados();
                        }
                        catch (Exception ex)
                        {
                            Mensagens.NomeDoMetodo = "Adicionar";
                            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                            return;
                        }
                    }
                }
                else if (poupancaModel.Id > 0 && !string.IsNullOrEmpty(poupancaModel.Valor))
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
            return _comandoAdicionarPoupanca;
        }
    }

    private ICommand _comandoEditarPoupanca;
    public ICommand ComandoEditarPoupanca
    {
        get
        {
            _comandoEditarPoupanca ??= new RelayCommand(param =>
            {
                PoupancaModel poupancaModel = new();
                poupancaModel = PoupancaModel;

                if (poupancaModel.Id > 0 && !string.IsNullOrEmpty(poupancaModel.Valor))
                {
                    try
                    {
                        PoupancaRepositorio poupancaRepositorio = new();
                        Poupanca poupanca = new()
                        {
                            Id = poupancaModel.Id,
                            NomeCategoria = poupancaModel.NomeCategoria,
                            NomeSubcategoria = poupancaModel.NomeSubcategoria,
                            Valor = Convert.ToDecimal(poupancaModel.Valor.ToString().Replace("R$", "")),
                            Tipo = poupancaModel.Tipo,
                            Data = poupancaModel.Data,
                        };
                        poupancaRepositorio.Editar(poupanca);
                        Mensagens.SucessoAoEditar(poupanca.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (poupancaModel.Id == 0 && !string.IsNullOrEmpty(poupancaModel.Valor))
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
            return _comandoEditarPoupanca;
        }
    }

    private ICommand _comandoExcluirPoupanca;
    public ICommand ComandoExcluirPoupanca
    {
        get
        {
            _comandoExcluirPoupanca ??= new RelayCommand(param =>
            {
                PoupancaModel poupancaModel = new();
                poupancaModel = PoupancaModel;

                if (poupancaModel.Id > 0 && !string.IsNullOrEmpty(poupancaModel.Valor))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(poupancaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        PoupancaRepositorio poupancaRepositorio = new();
                        Poupanca poupanca = new()
                        {
                            Id = poupancaModel.Id
                        };
                        poupancaRepositorio.Excluir(poupanca);
                        Mensagens.SucessoAoExcluir(poupanca.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (poupancaModel.Id == 0 && !string.IsNullOrEmpty(poupancaModel.Valor))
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
            return _comandoExcluirPoupanca;
        }
    }

    private ICommand _comandoAtualizarPoupanca;
    public ICommand ComandoAtualizarPoupanca
    {
        get
        {
            _comandoAtualizarPoupanca ??= new RelayCommand(param =>
            {
                PoupancaModel.NomeCategoria = CategoriaModel.ListaDeCategorias[0].NomeCategoria;
                PoupancaModel.NomeSubcategoria = SubcategoriaModel.ListaDeSubcategorias[0].NomeSubcategoria;
                PoupancaModel.Data = DateTime.Now;
                AnoModel.AnoDoCadastro = DateTime.Now.Year.ToString();
                LimparDados();
            });
            return _comandoAtualizarPoupanca;
        }
    }

    private ICommand _comandoDuploClickPoupanca;
    public ICommand ComandoDuploClickPoupanca
    {
        get
        {
            _comandoDuploClickPoupanca ??= new RelayCommand(param =>
            {
                if (param is Poupanca poupanca)
                {
                    PoupancaModel.Id = poupanca.Id;
                    PoupancaModel.NomeCategoria = poupanca.NomeCategoria;
                    PoupancaModel.NomeSubcategoria = poupanca.NomeSubcategoria;
                    PoupancaModel.Valor = poupanca.Valor.ToString();
                    PoupancaModel.Data = poupanca.Data;
                    PoupancaModel.Tipo = poupanca.Tipo;
                    AnoModel.AnoDoCadastro = poupanca.Data.Year.ToString();
                }
            });
            return _comandoDuploClickPoupanca;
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
                            PoupancaModel.Valor = txt.Text;
                        }
                    }
                }
            });
            return _comandoDeFormatarValor;
        }
    }
}

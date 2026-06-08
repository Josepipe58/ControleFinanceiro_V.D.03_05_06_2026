using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Investimentos;

public partial class InvestimentoViewModel // InvestimentoComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarInvestimento;
    public ICommand ComandoAdicionarInvestimento
    {
        get
        {
            _comandoAdicionarInvestimento ??= new RelayCommand(param =>
            {
                InvestimentoModel investimentoModel = new();
                investimentoModel = InvestimentoModel;

                if (investimentoModel.Id == 0 && !string.IsNullOrEmpty(investimentoModel.Valor))
                {
                    Investimento investimento = new()
                    {
                        NomeCategoria = investimentoModel.NomeCategoria,
                        NomeSubcategoria = investimentoModel.NomeSubcategoria,
                        Valor = Convert.ToDecimal(investimentoModel.Valor.ToString().Replace("R$", "")),
                        Tipo = investimentoModel.Tipo,
                        Data = investimentoModel.Data,
                    };
                    Receita receita = new()
                    {
                        NomeCategoria = investimentoModel.NomeCategoria,
                        NomeSubcategoria = investimentoModel.NomeSubcategoria,
                        Valor = Convert.ToDecimal(investimentoModel.Valor.ToString().Replace("R$", "")),
                        Tipo = investimentoModel.Tipo,
                        Data = investimentoModel.Data,
                    };
                    if (investimentoModel.NomeCategoria == "Renda de Investimentos")
                    {
                        try
                        {
                            InvestimentoRepositorio investimentoRepositorio = new();
                            ReceitaRepositorio receitaRepositorio = new();
                            if (investimentoModel.NomeCategoria == "Renda de Investimentos")//Não mudar esses dois ifs senão dá erro.
                                receitaRepositorio.Adicionar(receita);
                            if (investimentoModel.NomeCategoria == "Renda de Investimentos")
                                investimentoRepositorio.Adicionar(investimento);

                            MessageBox.Show("O registro de Receita foi adicionado com sucesso. Código do registro: " + receita.Id + "\n" +
                               "O registro de Investimento foi adicionado com sucesso.Código do registro: " + investimento.Id, "Aviso",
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
                            InvestimentoRepositorio investimentoRepositorio = new();
                            investimentoRepositorio.Adicionar(investimento);
                            Mensagens.SucessoAoAdicionar(investimento.Id);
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
                else if (investimentoModel.Id > 0 && !string.IsNullOrEmpty(investimentoModel.Valor))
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
            return _comandoAdicionarInvestimento;
        }
    }

    private ICommand _comandoEditarInvestimento;
    public ICommand ComandoEditarInvestimento
    {
        get
        {
            _comandoEditarInvestimento ??= new RelayCommand(param =>
            {
                InvestimentoModel investimentoModel = new();
                investimentoModel = InvestimentoModel;

                if (investimentoModel.Id > 0 && !string.IsNullOrEmpty(investimentoModel.Valor))
                {
                    try
                    {
                        InvestimentoRepositorio investimentoRepositorio = new();
                        Investimento investimento = new()
                        {
                            Id = investimentoModel.Id,
                            NomeCategoria = investimentoModel.NomeCategoria,
                            NomeSubcategoria = investimentoModel.NomeSubcategoria,
                            Valor = Convert.ToDecimal(investimentoModel.Valor.ToString().Replace("R$", "")),
                            Tipo = investimentoModel.Tipo,
                            Data = investimentoModel.Data,
                        };
                        investimentoRepositorio.Editar(investimento);
                        Mensagens.SucessoAoEditar(investimento.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (investimentoModel.Id == 0 && !string.IsNullOrEmpty(investimentoModel.Valor))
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
            return _comandoEditarInvestimento;
        }
    }

    private ICommand _comandoExcluirInvestimento;
    public ICommand ComandoExcluirInvestimento
    {
        get
        {
            _comandoExcluirInvestimento ??= new RelayCommand(param =>
            {
                InvestimentoModel investimentoModel = new();
                investimentoModel = InvestimentoModel;

                if (investimentoModel.Id > 0 && !string.IsNullOrEmpty(investimentoModel.Valor))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(investimentoModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        InvestimentoRepositorio investimentoRepositorio = new();
                        Investimento investimento = new()
                        {
                            Id = investimentoModel.Id
                        };
                        investimentoRepositorio.Excluir(investimento);
                        Mensagens.SucessoAoExcluir(investimento.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (investimentoModel.Id == 0 && !string.IsNullOrEmpty(investimentoModel.Valor))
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
            return _comandoExcluirInvestimento;
        }
    }

    private ICommand _comandoAtualizarInvestimento;
    public ICommand ComandoAtualizarInvestimento
    {
        get
        {
            _comandoAtualizarInvestimento ??= new RelayCommand(param =>
            {
                InvestimentoModel.NomeCategoria = CategoriaModel.ListaDeCategorias[0].NomeCategoria;
                InvestimentoModel.NomeSubcategoria = SubcategoriaModel.ListaDeSubcategorias[0].NomeSubcategoria;
                InvestimentoModel.Data = DateTime.Now;
                AnoModel.AnoDoCadastro = DateTime.Now.Year.ToString();
                LimparDados();
            });
            return _comandoAtualizarInvestimento;
        }
    }

    private ICommand _comandoDuploClickInvestimento;
    public ICommand ComandoDuploClickInvestimento
    {
        get
        {
            _comandoDuploClickInvestimento ??= new RelayCommand(param =>
            {
                if (param is Investimento investimento)
                {
                    InvestimentoModel.Id = investimento.Id;
                    InvestimentoModel.NomeCategoria = investimento.NomeCategoria;
                    InvestimentoModel.NomeSubcategoria = investimento.NomeSubcategoria;
                    InvestimentoModel.Valor = investimento.Valor.ToString();
                    InvestimentoModel.Data = investimento.Data;
                    InvestimentoModel.Tipo = investimento.Tipo;
                    AnoModel.AnoDoCadastro = investimento.Data.Year.ToString();
                }
            });
            return _comandoDuploClickInvestimento;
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
                            InvestimentoModel.Valor = txt.Text;
                        }
                    }
                }
            });
            return _comandoDeFormatarValor;
        }
    }
}

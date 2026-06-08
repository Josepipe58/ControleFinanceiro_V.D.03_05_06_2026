using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Aposentadorias;

public partial class AposentadoriaViewModel //AposentadoriaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarAposentadoria;
    public ICommand ComandoAdicionarAposentadoria
    {
        get
        {
            _comandoAdicionarAposentadoria ??= new RelayCommand(param =>
            {
                AposentadoriaModel aposentadoriaModel = new();
                aposentadoriaModel = AposentadoriaModel;

                if (aposentadoriaModel.Id == 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceDoAumento))
                {
                    try
                    {
                        AposentadoriaRepositorio aposentadoriaRepositorio = new();
                        Aposentadoria aposentadoria = new()
                        {
                            Data = aposentadoriaModel.Data,
                            IndiceDoAumento = Convert.ToDecimal(aposentadoriaModel.IndiceDoAumento.Replace("%", "")),
                            ValorDoAumento = Convert.ToDecimal(aposentadoriaModel.ValorDoAumento.Replace("R$", "")),
                            AtualizarValor = Convert.ToDecimal(aposentadoriaModel.AtualizarValor),
                            ValorDoBeneficio = Convert.ToDecimal(aposentadoriaModel.ValorDoBeneficio.Replace("R$", "")),
                        };
                        aposentadoriaRepositorio.Adicionar(aposentadoria);
                        Mensagens.SucessoAoAdicionar(aposentadoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (aposentadoriaModel.Id > 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceDoAumento))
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
            return _comandoAdicionarAposentadoria;
        }
    }

    private ICommand _comandoEditarAposentadoria;
    public ICommand ComandoEditarAposentadoria
    {
        get
        {
            _comandoEditarAposentadoria ??= new RelayCommand(param =>
            {
                AposentadoriaModel aposentadoriaModel = new();
                aposentadoriaModel = AposentadoriaModel;

                if (aposentadoriaModel.Id > 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceDoAumento))
                {
                    try
                    {
                        AposentadoriaRepositorio aposentadoriaRepositorio = new();
                        Aposentadoria aposentadoria = new()
                        {
                            Id = aposentadoriaModel.Id,
                            Data = aposentadoriaModel.Data,
                            IndiceDoAumento = Convert.ToDecimal(aposentadoriaModel.IndiceDoAumento.Replace("%", "")),
                            ValorDoAumento = Convert.ToDecimal(aposentadoriaModel.ValorDoAumento.Replace("R$", "")),
                            AtualizarValor = Convert.ToDecimal(aposentadoriaModel.AtualizarValor.Replace("R$", "")),
                            ValorDoBeneficio = Convert.ToDecimal(aposentadoriaModel.ValorDoBeneficio.Replace("R$", "")),
                        };
                        aposentadoriaRepositorio.Editar(aposentadoria);
                        Mensagens.SucessoAoEditar(aposentadoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (aposentadoriaModel.Id == 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceDoAumento))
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
            return _comandoEditarAposentadoria;
        }
    }

    private ICommand _comandoExcluirAposentadoria;
    public ICommand ComandoExcluirAposentadoria
    {
        get
        {
            _comandoExcluirAposentadoria ??= new RelayCommand(param =>
            {
                AposentadoriaModel aposentadoriaModel = new();
                aposentadoriaModel = AposentadoriaModel;

                if (aposentadoriaModel.Id > 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceDoAumento))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(aposentadoriaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        AposentadoriaRepositorio aposentadoriaRepositorio = new();
                        Aposentadoria aposentadoria = new()
                        {
                            Id = aposentadoriaModel.Id
                        };
                        aposentadoriaRepositorio.Excluir(aposentadoria);
                        Mensagens.SucessoAoExcluir(aposentadoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (aposentadoriaModel.Id == 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceDoAumento))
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
            return _comandoExcluirAposentadoria;
        }
    }

    private ICommand _comandoAtualizarAposentadoria;
    public ICommand ComandoAtualizarAposentadoria
    {
        get
        {
            _comandoAtualizarAposentadoria ??= new RelayCommand(param =>
            {
                LimparDados();
            });
            return _comandoAtualizarAposentadoria;
        }
    }

    private ICommand _comandoDuploClickAposentadoria;
    public ICommand ComandoDuploClickAposentadoria
    {
        get
        {
            _comandoDuploClickAposentadoria ??= new RelayCommand(param =>
            {
                if (param is Aposentadoria aposentadoria)
                {
                    AposentadoriaModel.Id = aposentadoria.Id;
                    AposentadoriaModel.Data = aposentadoria.Data;
                    AposentadoriaModel.IndiceDoAumento = aposentadoria.IndiceDoAumento.ToString();
                    AposentadoriaModel.ValorDoAumento = aposentadoria.ValorDoAumento.ToString();
                    AposentadoriaModel.AtualizarValor = aposentadoria.AtualizarValor.ToString();
                    AposentadoriaModel.ValorDoBeneficio = aposentadoria.ValorDoBeneficio.ToString();
                    AposentadoriaModel.ValorAnoAnterior = aposentadoria.ValorDoBeneficio.ToString();
                }
            });
            return _comandoDuploClickAposentadoria;
        }
    }

    //Comando do evento KeyDown ao presssionar a tecla Enter.
    private ICommand _comandoCalcularReajusteAposentadoria;
    public ICommand ComandoCalcularReajusteAposentadoria
    {
        get
        {
            _comandoCalcularReajusteAposentadoria ??= new RelayCommand(param =>
            {
                if (param is KeyEventArgs e && e.Key == Key.Enter)
                {
                    // Obtém o TextBox do sender
                    if (e.OriginalSource is TextBox txt)
                    {
                        if (double.TryParse(txt.Text.ToString().Replace("%", "").Trim(), out double valorDouble))
                        {
                            txt.Text = string.Format("{0:p}", valorDouble / 100);
                            // Atualiza o valor no ViewModel
                            AposentadoriaModel.IndiceDoAumento = txt.Text;
                            //CalcularReajusteAposentadoria();

                            double saldoAnterior = 0;
                            if (!string.IsNullOrEmpty(AposentadoriaModel.ValorAnoAnterior))
                            {
                                saldoAnterior = Convert.ToDouble(AposentadoriaModel.ValorAnoAnterior);
                            }

                            double indiceIndiceDoAumento = 0;
                            if (!string.IsNullOrEmpty(AposentadoriaModel.IndiceDoAumento))
                            {
                                indiceIndiceDoAumento = Convert.ToDouble(AposentadoriaModel.IndiceDoAumento.Replace("%", ""));
                            }

                            double valorDoAumento = saldoAnterior * indiceIndiceDoAumento / 100;
                            AposentadoriaModel.ValorDoAumento = Convert.ToString(valorDoAumento);
                            if (!string.IsNullOrEmpty(AposentadoriaModel.ValorDoAumento))
                            {
                                double formatarValor = Convert.ToDouble(AposentadoriaModel.ValorDoAumento.ToString());
                                AposentadoriaModel.ValorDoAumento = string.Format("{0:C}", formatarValor);
                            }

                            double beneficio = saldoAnterior + valorDoAumento;
                            AposentadoriaModel.ValorDoBeneficio = Convert.ToString(beneficio);
                            double formatarSaldoAtual = Convert.ToDouble(AposentadoriaModel.ValorDoBeneficio.ToString());
                            AposentadoriaModel.ValorDoBeneficio = string.Format("{0:C}", formatarSaldoAtual);
                        }
                    }
                }
            });
            return _comandoCalcularReajusteAposentadoria;
        }
    }

    //Comando do evento KeyDown ao presssionar a tecla Enter.
    private ICommand _comandoAtualizarReajusteAposentadoria;
    public ICommand ComandoAtualizarReajusteAposentadoria
    {
        get
        {
            _comandoAtualizarReajusteAposentadoria ??= new RelayCommand(param =>
            {

                if (param is KeyEventArgs e && e.Key == Key.Enter)
                {
                    if (!string.IsNullOrEmpty(AposentadoriaModel.AtualizarValor))
                    {
                        double beneficio = Convert.ToDouble(AposentadoriaModel.ValorDoBeneficio.Replace("R$", ""));
                        double atualizarValor = double.Parse(AposentadoriaModel.AtualizarValor);
                        beneficio = beneficio + atualizarValor;
                        AposentadoriaModel.ValorDoBeneficio = string.Format("{0:c}", beneficio);
                    }
                    else
                    {
                        Mensagens.PreencherCampoVazio();
                        return;
                    }
                }
            });
            return _comandoAtualizarReajusteAposentadoria;
        }
    }
}

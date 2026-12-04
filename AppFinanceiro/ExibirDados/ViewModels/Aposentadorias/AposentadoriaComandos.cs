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
                            IndiceDoAumento = Moeda.ParsearPercentual(aposentadoriaModel.IndiceDoAumento),
                            ValorDoAumento = Moeda.Parsear(aposentadoriaModel.ValorDoAumento),
                            AtualizarValor = Moeda.Parsear(aposentadoriaModel.AtualizarValor),
                            ValorDoBeneficio = Moeda.Parsear(aposentadoriaModel.ValorDoBeneficio),
                        };
                        aposentadoriaRepositorio.Adicionar(aposentadoria);
                        Mensagens.SucessoAoAdicionar(aposentadoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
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
                            IndiceDoAumento = Moeda.ParsearPercentual(aposentadoriaModel.IndiceDoAumento),
                            ValorDoAumento = Moeda.Parsear(aposentadoriaModel.ValorDoAumento),
                            AtualizarValor = Moeda.Parsear(aposentadoriaModel.AtualizarValor),
                            ValorDoBeneficio = Moeda.Parsear(aposentadoriaModel.ValorDoBeneficio),
                        };
                        aposentadoriaRepositorio.Editar(aposentadoria);
                        Mensagens.SucessoAoEditar(aposentadoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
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
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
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
                    AposentadoriaModel.IndiceDoAumento = Moeda.FormatarPercentual(aposentadoria.IndiceDoAumento);
                    AposentadoriaModel.ValorDoAumento = Moeda.Formatar(aposentadoria.ValorDoAumento);
                    AposentadoriaModel.AtualizarValor = Moeda.Formatar(aposentadoria.AtualizarValor);
                    AposentadoriaModel.ValorDoBeneficio = Moeda.Formatar(aposentadoria.ValorDoBeneficio);
                    AposentadoriaModel.ValorAnoAnterior = Moeda.Formatar(aposentadoria.ValorDoBeneficio);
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
                        if (Moeda.TryParsePercentual(txt.Text, out decimal percentual))
                        {
                            txt.Text = Moeda.FormatarPercentual(percentual);
                            // Atualiza o valor no ViewModel
                            AposentadoriaModel.IndiceDoAumento = txt.Text;

                            decimal saldoAnterior = Moeda.Parsear(AposentadoriaModel.ValorAnoAnterior);
                            decimal valorDoAumento = saldoAnterior * percentual / 100m;

                            AposentadoriaModel.ValorDoAumento = Moeda.Formatar(valorDoAumento);
                            AposentadoriaModel.ValorDoBeneficio = Moeda.Formatar(saldoAnterior + valorDoAumento);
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
                        decimal beneficio = Moeda.Parsear(AposentadoriaModel.ValorDoBeneficio);
                        decimal atualizarValor = Moeda.Parsear(AposentadoriaModel.AtualizarValor);
                        AposentadoriaModel.ValorDoBeneficio = Moeda.Formatar(beneficio + atualizarValor);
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

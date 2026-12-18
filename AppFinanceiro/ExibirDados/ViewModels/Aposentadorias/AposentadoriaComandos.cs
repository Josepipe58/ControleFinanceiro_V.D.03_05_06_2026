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

                if (aposentadoriaModel.Id == 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceAumento))
                {
                    try
                    {
                        AposentadoriaRepositorio aposentadoriaRepositorio = new();
                        Aposentadoria aposentadoria = new()
                        {
                            Data = aposentadoriaModel.Data,
                            IndiceAumento = Moeda.ParsearPercentual(aposentadoriaModel.IndiceAumento),
                            ValorAumento = Moeda.Parsear(aposentadoriaModel.ValorAumento),
                            AtualizarValor = Moeda.Parsear(aposentadoriaModel.AtualizarValor),
                            ValorBeneficio = Moeda.Parsear(aposentadoriaModel.ValorBeneficio),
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
                else if (aposentadoriaModel.Id > 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceAumento))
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

                if (aposentadoriaModel.Id > 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceAumento))
                {
                    try
                    {
                        AposentadoriaRepositorio aposentadoriaRepositorio = new();
                        Aposentadoria aposentadoria = new()
                        {
                            Id = aposentadoriaModel.Id,
                            Data = aposentadoriaModel.Data,
                            IndiceAumento = Moeda.ParsearPercentual(aposentadoriaModel.IndiceAumento),
                            ValorAumento = Moeda.Parsear(aposentadoriaModel.ValorAumento),
                            AtualizarValor = Moeda.Parsear(aposentadoriaModel.AtualizarValor),
                            ValorBeneficio = Moeda.Parsear(aposentadoriaModel.ValorBeneficio),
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
                else if (aposentadoriaModel.Id == 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceAumento))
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

                if (aposentadoriaModel.Id > 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceAumento))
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
                else if (aposentadoriaModel.Id == 0 && !string.IsNullOrEmpty(aposentadoriaModel.IndiceAumento))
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
                    AposentadoriaModel.IndiceAumento = Moeda.FormatarPercentual(aposentadoria.IndiceAumento);
                    AposentadoriaModel.ValorAumento = Moeda.Formatar(aposentadoria.ValorAumento);
                    AposentadoriaModel.AtualizarValor = Moeda.Formatar(aposentadoria.AtualizarValor);
                    AposentadoriaModel.ValorBeneficio = Moeda.Formatar(aposentadoria.ValorBeneficio);
                    AposentadoriaModel.ValorAnoAnterior = Moeda.Formatar(aposentadoria.ValorBeneficio);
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
                            AposentadoriaModel.IndiceAumento = txt.Text;

                            decimal saldoAnterior = Moeda.Parsear(AposentadoriaModel.ValorAnoAnterior);
                            decimal valorAumento = saldoAnterior * percentual / 100m;

                            AposentadoriaModel.ValorAumento = Moeda.Formatar(valorAumento);
                            AposentadoriaModel.ValorBeneficio = Moeda.Formatar(saldoAnterior + valorAumento);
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
                        decimal beneficio = Moeda.Parsear(AposentadoriaModel.ValorBeneficio);
                        decimal atualizarValor = Moeda.Parsear(AposentadoriaModel.AtualizarValor);
                        AposentadoriaModel.ValorBeneficio = Moeda.Formatar(beneficio + atualizarValor);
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

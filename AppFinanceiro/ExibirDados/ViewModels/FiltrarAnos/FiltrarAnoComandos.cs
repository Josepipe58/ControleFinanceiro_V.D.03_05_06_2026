using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.FiltrarAnos;

public partial class FiltrarAnoViewModel //FiltrarAnoComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarAno;
    public ICommand ComandoAdicionarAno
    {
        get
        {
            _comandoAdicionarAno ??= new RelayCommand(param =>
            {
                FiltrarAnoModel filtrarAnoModel = new();
                filtrarAnoModel = FiltrarAnoModel;

                if (filtrarAnoModel.Id == 0 && filtrarAnoModel.PesquisarAno > 0)
                {
                    try
                    {
                        FiltrarAnoRepositorio filtrarAnoRepositorio = new();
                        FiltrarAno ano = new()
                        {
                            PesquisarAno = filtrarAnoModel.PesquisarAno
                        };
                        filtrarAnoRepositorio.Adicionar(ano);
                        Mensagens.SucessoAoAdicionar(ano.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
                    }
                }
                else if (filtrarAnoModel.Id > 0 && filtrarAnoModel.PesquisarAno > 0)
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
            return _comandoAdicionarAno;
        }
    }

    private ICommand _comandoEditarAno;
    public ICommand ComandoEditarAno
    {
        get
        {
            _comandoEditarAno ??= new RelayCommand(param =>
            {
                FiltrarAnoModel filtrarAnoModel = new();
                filtrarAnoModel = FiltrarAnoModel;

                if (filtrarAnoModel.Id > 0 && filtrarAnoModel.PesquisarAno > 0)
                {
                    try
                    {
                        FiltrarAnoRepositorio filtrarAnoRepositorio = new();
                        FiltrarAno ano = new()
                        {
                            Id = filtrarAnoModel.Id,
                            PesquisarAno = filtrarAnoModel.PesquisarAno
                        };
                        filtrarAnoRepositorio.Editar(ano);
                        Mensagens.SucessoAoEditar(ano.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
                    }
                }
                else if (filtrarAnoModel.Id == 0 && filtrarAnoModel.PesquisarAno > 0)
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
            return _comandoEditarAno;
        }
    }

    private ICommand _comandoExcluirAno;
    public ICommand ComandoExcluirAno
    {
        get
        {
            _comandoExcluirAno ??= new RelayCommand(param =>
            {
                FiltrarAnoModel filtrarAnoModel = new();
                filtrarAnoModel = FiltrarAnoModel;

                if (filtrarAnoModel.Id > 0 && filtrarAnoModel.PesquisarAno > 0)
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(filtrarAnoModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        FiltrarAnoRepositorio filtrarAnoRepositorio = new();
                        FiltrarAno ano = new()
                        {
                            Id = filtrarAnoModel.Id
                        };
                        filtrarAnoRepositorio.Excluir(ano);
                        Mensagens.SucessoAoExcluir(ano.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
                        return;
                    }
                }
                else if (filtrarAnoModel.Id == 0 && filtrarAnoModel.PesquisarAno > 0)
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
            return _comandoExcluirAno;
        }
    }

    private ICommand _comandoAtualizarAno;
    public ICommand ComandoAtualizarAno
    {
        get
        {
            _comandoAtualizarAno ??= new RelayCommand(param =>
            {
                LimparDados();
            });
            return _comandoAtualizarAno;
        }
    }

    private ICommand _comandoDuploClickAno;
    public ICommand ComandoDuploClickAno
    {
        get
        {
            _comandoDuploClickAno ??= new RelayCommand(param =>
            {
                if (param is FiltrarAno ano)
                {
                    FiltrarAnoModel.Id = ano.Id;
                    FiltrarAnoModel.PesquisarAno = ano.PesquisarAno;
                }
            });
            return _comandoDuploClickAno;
        }
    }
}

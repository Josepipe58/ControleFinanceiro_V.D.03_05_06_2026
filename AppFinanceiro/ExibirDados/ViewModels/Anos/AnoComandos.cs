using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Anos;

public partial class AnoViewModel //AnoComandos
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
                AnoModel anoModel = new();
                anoModel = AnoModel;

                if (anoModel.Id == 0 && !string.IsNullOrWhiteSpace(anoModel.AnoDoCadastro))
                {
                    try
                    {
                        AnoRepositorio anoRepositorio = new();
                        Ano ano = new()
                        {
                            AnoDoCadastro = anoModel.AnoDoCadastro
                        };
                        anoRepositorio.Adicionar(ano);
                        Mensagens.SucessoAoAdicionar(ano.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (anoModel.Id > 0 && !string.IsNullOrWhiteSpace(anoModel.AnoDoCadastro))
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
                AnoModel anoModel = new();
                anoModel = AnoModel;

                if (anoModel.Id > 0 && !string.IsNullOrWhiteSpace(anoModel.AnoDoCadastro))
                {
                    try
                    {
                        AnoRepositorio anoRepositorio = new();
                        Ano ano = new()
                        {
                            Id = anoModel.Id,
                            AnoDoCadastro = anoModel.AnoDoCadastro
                        };
                        anoRepositorio.Editar(ano);
                        Mensagens.SucessoAoEditar(ano.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (anoModel.Id == 0 && !string.IsNullOrWhiteSpace(anoModel.AnoDoCadastro))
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
                AnoModel anoModel = new();
                anoModel = AnoModel;

                if (anoModel.Id > 0 && !string.IsNullOrWhiteSpace(anoModel.AnoDoCadastro))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(anoModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        AnoRepositorio anoRepositorio = new();
                        Ano ano = new()
                        {
                            Id = anoModel.Id
                        };
                        anoRepositorio.Excluir(ano);
                        Mensagens.SucessoAoExcluir(ano.Id);
                        LimparDados();
                    }
                    catch (Exception erro)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(erro, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (anoModel.Id == 0 && !string.IsNullOrWhiteSpace(anoModel.AnoDoCadastro))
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
                if (param is Ano ano)
                {
                    AnoModel.Id = ano.Id;
                    AnoModel.AnoDoCadastro = ano.AnoDoCadastro;
                }
            });
            return _comandoDuploClickAno;
        }
    }
}

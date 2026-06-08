using AppFinanceiro.AcessarDados.Entidades.Categorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.CategoriasFinancas;

public partial class CategoriaFinancaViewModel//CategoriaConsultarFinancaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarCategoriaFinanca;
    public ICommand ComandoAdicionarCategoriaFinanca
    {
        get
        {
            _comandoAdicionarCategoriaFinanca ??= new RelayCommand(param =>
            {
                CategoriaFinancaModel categoriaFinancaModel = new();
                categoriaFinancaModel = CategoriaFinancaModel;

                if (categoriaFinancaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaFinancaModel.NomeCategoria))
                {
                    try
                    {
                        CategoriaFinancaRepositorio categoriaFinancaRepositorio = new();
                        CategoriaFinanca categoriaConsultarFinanca = new()
                        {
                            NomeCategoria = categoriaFinancaModel.NomeCategoria
                        };
                        categoriaFinancaRepositorio.Adicionar(categoriaConsultarFinanca);
                        Mensagens.SucessoAoAdicionar(categoriaConsultarFinanca.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaFinancaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaFinancaModel.NomeCategoria))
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
            return _comandoAdicionarCategoriaFinanca;
        }
    }

    private ICommand _comandoEditarCategoriaFinanca;
    public ICommand ComandoEditarCategoriaFinanca
    {
        get
        {
            _comandoEditarCategoriaFinanca ??= new RelayCommand(param =>
            {
                CategoriaFinancaModel categoriaFinancaModel = new();
                categoriaFinancaModel = CategoriaFinancaModel;

                if (categoriaFinancaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaFinancaModel.NomeCategoria))
                {
                    try
                    {
                        CategoriaFinancaRepositorio categoriaFinancaRepositorio = new();
                        CategoriaFinanca categoriaConsultarFinanca = new()
                        {
                            Id = categoriaFinancaModel.Id,
                            NomeCategoria = categoriaFinancaModel.NomeCategoria,
                        };
                        categoriaFinancaRepositorio.Editar(categoriaConsultarFinanca);
                        Mensagens.SucessoAoEditar(categoriaConsultarFinanca.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaFinancaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaFinancaModel.NomeCategoria))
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
            return _comandoEditarCategoriaFinanca;
        }
    }

    private ICommand _comandoExcluirCategoriaFinanca;
    public ICommand ComandoExcluirCategoriaFinanca
    {
        get
        {
            _comandoExcluirCategoriaFinanca ??= new RelayCommand(param =>
            {
                CategoriaFinancaModel categoriaFinancaModel = new();
                categoriaFinancaModel = CategoriaFinancaModel;

                if (categoriaFinancaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaFinancaModel.NomeCategoria))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(categoriaFinancaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        CategoriaFinancaRepositorio categoriaFinancaRepositorio = new();
                        CategoriaFinanca categoriaConsultarFinanca = new()
                        {
                            Id = categoriaFinancaModel.Id
                        };
                        categoriaFinancaRepositorio.Excluir(categoriaConsultarFinanca);
                        Mensagens.SucessoAoExcluir(categoriaConsultarFinanca.Id);
                        LimparDados();
                    }
                    catch (Exception erro)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(erro, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (categoriaFinancaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaFinancaModel.NomeCategoria))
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
            return _comandoExcluirCategoriaFinanca;
        }
    }

    private ICommand _comandoAtualizarCategoriaFinanca;
    public ICommand ComandoAtualizarCategoriaFinanca
    {
        get
        {
            _comandoAtualizarCategoriaFinanca ??= new RelayCommand(param =>
            {
                LimparDados();
            });
            return _comandoAtualizarCategoriaFinanca;
        }
    }

    private ICommand _comandoDuploClickCategoriaFinanca;
    public ICommand ComandoDuploClickCategoriaFinanca
    {
        get
        {
            _comandoDuploClickCategoriaFinanca ??= new RelayCommand(param =>
            {
                if (param is CategoriaFinanca categoriaConsultarFinanca)
                {
                    CategoriaFinancaModel.Id = categoriaConsultarFinanca.Id;
                    CategoriaFinancaModel.NomeCategoria = categoriaConsultarFinanca.NomeCategoria;
                }
            });
            return _comandoDuploClickCategoriaFinanca;
        }
    }
}

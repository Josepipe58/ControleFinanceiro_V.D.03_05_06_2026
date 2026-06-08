using AppFinanceiro.AcessarDados.Entidades.Categorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Categorias;

public partial class CategoriaViewModel// CategoriaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarCategoria;
    public ICommand ComandoAdicionarCategoria
    {
        get
        {
            _comandoAdicionarCategoria ??= new RelayCommand(param =>
            {
                CategoriaModel categoriaModel = new();
                categoriaModel = CategoriaModel;

                if (categoriaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaModel.NomeCategoria))
                {
                    try
                    {
                        CategoriaRepositorio categoriaRepositorio = new();
                        Categoria categoria = new()
                        {
                            NomeCategoria = categoriaModel.NomeCategoria,
                            FiltrarCategoriaId = categoriaModel.FiltrarCategoriaId
                        };
                        categoriaRepositorio.Adicionar(categoria);
                        Mensagens.SucessoAoAdicionar(categoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaModel.NomeCategoria))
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
            return _comandoAdicionarCategoria;
        }
    }

    private ICommand _comandoEditarCategoria;
    public ICommand ComandoEditarCategoria
    {
        get
        {
            _comandoEditarCategoria ??= new RelayCommand(param =>
            {
                CategoriaModel categoriaModel = new();
                categoriaModel = CategoriaModel;

                if (categoriaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaModel.NomeCategoria))
                {
                    try
                    {
                        CategoriaRepositorio categoriaRepositorio = new();
                        Categoria categoria = new()
                        {
                            Id = categoriaModel.Id,
                            NomeCategoria = categoriaModel.NomeCategoria,
                            FiltrarCategoriaId = categoriaModel.FiltrarCategoriaId
                        };
                        categoriaRepositorio.Editar(categoria);
                        Mensagens.SucessoAoEditar(categoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaModel.NomeCategoria))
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
            return _comandoEditarCategoria;
        }
    }

    private ICommand _comandoExcluirCategoria;
    public ICommand ComandoExcluirCategoria
    {
        get
        {
            _comandoExcluirCategoria ??= new RelayCommand(param =>
            {
                CategoriaModel categoriaModel = new();
                categoriaModel = CategoriaModel;

                if (categoriaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaModel.NomeCategoria))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(categoriaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        CategoriaRepositorio categoriaRepositorio = new();
                        Categoria categoria = new()
                        {
                            Id = categoriaModel.Id
                        };
                        categoriaRepositorio.Excluir(categoria);
                        Mensagens.SucessoAoExcluir(categoria.Id);
                        LimparDados();
                    }
                    catch (Exception erro)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(erro, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (categoriaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaModel.NomeCategoria))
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
            return _comandoExcluirCategoria;
        }
    }

    private ICommand _comandoAtualizarCategoria;
    public ICommand ComandoAtualizarCategoria
    {
        get
        {
            _comandoAtualizarCategoria ??= new RelayCommand(param =>
            {
                CategoriaModel.NomeDoFiltro = CategoriaModel.ListaDeFiltrarCategorias[0].NomeDoFiltro;
                LimparDados();
            });
            return _comandoAtualizarCategoria;
        }
    }

    private ICommand _comandoDuploClickCategoria;
    public ICommand ComandoDuploClickCategoria
    {
        get
        {
            _comandoDuploClickCategoria ??= new RelayCommand(param =>
            {
                if (param is Categoria categoria)
                {
                    CategoriaModel.Id = categoria.Id;
                    CategoriaModel.NomeCategoria = categoria.NomeCategoria;
                    CategoriaModel.FiltrarCategoriaId = categoria.FiltrarCategoriaId;
                    CategoriaModel.NomeDoFiltro = categoria.NomeDoFiltro;
                }
            });
            return _comandoDuploClickCategoria;
        }
    }
}

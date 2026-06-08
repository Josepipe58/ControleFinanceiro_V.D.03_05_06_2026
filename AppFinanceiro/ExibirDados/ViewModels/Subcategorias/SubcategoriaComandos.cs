using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Subcategorias;

public partial class SubcategoriaViewModel// SubcategoriaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarSubcategoria;
    public ICommand ComandoAdicionarSubcategoria
    {
        get
        {
            _comandoAdicionarSubcategoria ??= new RelayCommand(param =>
            {
                SubcategoriaModel subcategoriaModel = new();
                subcategoriaModel = SubcategoriaModel;

                if (subcategoriaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaModel.NomeSubcategoria))
                {
                    try
                    {
                        SubcategoriaRepositorio subcategoriaRepositorio = new();
                        Subcategoria subcategoria = new()
                        {
                            NomeSubcategoria = subcategoriaModel.NomeSubcategoria,
                            CategoriaId = subcategoriaModel.CategoriaId
                        };
                        subcategoriaRepositorio.Adicionar(subcategoria);
                        Mensagens.SucessoAoAdicionar(subcategoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (subcategoriaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaModel.NomeSubcategoria))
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
            return _comandoAdicionarSubcategoria;
        }
    }

    private ICommand _comandoEditarSubcategoria;
    public ICommand ComandoEditarSubcategoria
    {
        get
        {
            _comandoEditarSubcategoria ??= new RelayCommand(param =>
            {
                SubcategoriaModel subcategoriaModel = new();
                subcategoriaModel = SubcategoriaModel;

                if (subcategoriaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaModel.NomeSubcategoria))
                {
                    try
                    {
                        SubcategoriaRepositorio subcategoriaRepositorio = new();
                        Subcategoria subcategoria = new()
                        {
                            Id = subcategoriaModel.Id,
                            NomeSubcategoria = subcategoriaModel.NomeSubcategoria,
                            CategoriaId = subcategoriaModel.CategoriaId
                        };
                        subcategoriaRepositorio.Editar(subcategoria);
                        Mensagens.SucessoAoEditar(subcategoria.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (subcategoriaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaModel.NomeSubcategoria))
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
            return _comandoEditarSubcategoria;
        }
    }

    private ICommand _comandoExcluirSubcategoria;
    public ICommand ComandoExcluirSubcategoria
    {
        get
        {
            _comandoExcluirSubcategoria ??= new RelayCommand(param =>
            {
                SubcategoriaModel subcategoriaModel = new();
                subcategoriaModel = SubcategoriaModel;

                if (subcategoriaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaModel.NomeSubcategoria))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(subcategoriaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        SubcategoriaRepositorio subcategoriaRepositorio = new();
                        Subcategoria subcategoria = new()
                        {
                            Id = subcategoriaModel.Id
                        };
                        subcategoriaRepositorio.Excluir(subcategoria);
                        Mensagens.SucessoAoExcluir(subcategoria.Id);
                        LimparDados();
                    }
                    catch (Exception erro)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(erro, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (subcategoriaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaModel.NomeSubcategoria))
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
            return _comandoExcluirSubcategoria;
        }
    }

    private ICommand _comandoAtualizarSubcategoria;
    public ICommand ComandoAtualizarSubcategoria
    {
        get
        {
            _comandoAtualizarSubcategoria ??= new RelayCommand(param =>
            {
                TextoPesquisa = string.Empty;
                SubcategoriaModel.NomeDoFiltro = CategoriaModel.ListaDeFiltrarCategorias[0].NomeDoFiltro;
                SubcategoriaModel.NomeCategoria = CategoriaModel.ListaDeCategorias[0].NomeCategoria;
                LimparDados();
            });
            return _comandoAtualizarSubcategoria;
        }
    }

    private ICommand _comandoDuploClickSubcategoria;
    public ICommand ComandoDuploClickSubcategoria
    {
        get
        {
            _comandoDuploClickSubcategoria ??= new RelayCommand(param =>
            {
                if (param is Subcategoria subcategoria)
                {
                    SubcategoriaModel.Id = subcategoria.Id;
                    SubcategoriaModel.NomeSubcategoria = subcategoria.NomeSubcategoria;
                    SubcategoriaModel.CategoriaId = subcategoria.CategoriaId;
                    SubcategoriaModel.NomeCategoria = subcategoria.NomeCategoria;
                    SubcategoriaModel.NomeDoFiltro = subcategoria.NomeDoFiltro;
                }
            });
            return _comandoDuploClickSubcategoria;
        }
    }
}

using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.SubcategoriasFinancas;

public partial class SubcategoriaFinancaViewModel// SubcategoriaFinancaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarSubcategoriaFinanca;
    public ICommand ComandoAdicionarSubcategoriaFinanca
    {
        get
        {
            _comandoAdicionarSubcategoriaFinanca ??= new RelayCommand(param =>
            {
                SubcategoriaFinancaModel subcategoriaFinancaModel = new();
                subcategoriaFinancaModel = SubcategoriaFinancaModel;

                if (subcategoriaFinancaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaFinancaModel.NomeSubcategoria))
                {
                    try
                    {
                        SubcategoriaFinancaRepositorio subcategoriaFinancaRepositorio = new();
                        SubcategoriaFinanca subcategoriaFinanca = new()
                        {
                            NomeSubcategoria = subcategoriaFinancaModel.NomeSubcategoria,
                            CategoriaFinancaId = subcategoriaFinancaModel.CategoriaFinancaId
                        };
                        subcategoriaFinancaRepositorio.Adicionar(subcategoriaFinanca);
                        Mensagens.SucessoAoAdicionar(subcategoriaFinanca.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (subcategoriaFinancaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaFinancaModel.NomeSubcategoria))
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
            return _comandoAdicionarSubcategoriaFinanca;
        }
    }

    private ICommand _comandoEditarSubcategoriaFinanca;
    public ICommand ComandoEditarSubcategoriaFinanca
    {
        get
        {
            _comandoEditarSubcategoriaFinanca ??= new RelayCommand(param =>
            {
                SubcategoriaFinancaModel subcategoriaFinancaModel = new();
                subcategoriaFinancaModel = SubcategoriaFinancaModel;

                if (subcategoriaFinancaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaFinancaModel.NomeSubcategoria))
                {
                    try
                    {
                        SubcategoriaFinancaRepositorio subcategoriaFinancaRepositorio = new();
                        SubcategoriaFinanca subcategoriaFinanca = new()
                        {
                            Id = subcategoriaFinancaModel.Id,
                            NomeSubcategoria = subcategoriaFinancaModel.NomeSubcategoria,
                            CategoriaFinancaId = subcategoriaFinancaModel.CategoriaFinancaId
                        };
                        subcategoriaFinancaRepositorio.Editar(subcategoriaFinanca);
                        Mensagens.SucessoAoEditar(subcategoriaFinanca.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (subcategoriaFinancaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaFinancaModel.NomeSubcategoria))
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
            return _comandoEditarSubcategoriaFinanca;
        }
    }

    private ICommand _comandoExcluirSubcategoriaFinanca;
    public ICommand ComandoExcluirSubcategoriaFinanca
    {
        get
        {
            _comandoExcluirSubcategoriaFinanca ??= new RelayCommand(param =>
            {
                SubcategoriaFinancaModel subcategoriaFinancaModel = new();
                subcategoriaFinancaModel = SubcategoriaFinancaModel;

                if (subcategoriaFinancaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaFinancaModel.NomeSubcategoria))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(subcategoriaFinancaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        SubcategoriaFinancaRepositorio subcategoriaFinancaRepositorio = new();
                        SubcategoriaFinanca subcategoriaFinanca = new()
                        {
                            Id = subcategoriaFinancaModel.Id
                        };
                        subcategoriaFinancaRepositorio.Excluir(subcategoriaFinanca);
                        Mensagens.SucessoAoExcluir(subcategoriaFinanca.Id);
                        LimparDados();
                    }
                    catch (Exception erro)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(erro, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (subcategoriaFinancaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaFinancaModel.NomeSubcategoria))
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
            return _comandoExcluirSubcategoriaFinanca;
        }
    }

    private ICommand _comandoAtualizarSubcategoriaFinanca;
    public ICommand ComandoAtualizarSubcategoriaFinanca
    {
        get
        {
            _comandoAtualizarSubcategoriaFinanca ??= new RelayCommand(param =>
            {
                SubcategoriaFinancaModel.NomeCategoria = CategoriaFinancaModel.ListaDeCategoriasFinanca[0].NomeCategoria;
                TextoPesquisa = string.Empty;
                LimparDados();
            });
            return _comandoAtualizarSubcategoriaFinanca;
        }
    }

    private ICommand _comandoDuploClickSubcategoriaFinanca;
    public ICommand ComandoDuploClickSubcategoriaFinanca
    {
        get
        {
            _comandoDuploClickSubcategoriaFinanca ??= new RelayCommand(param =>
            {
                if (param is SubcategoriaFinanca subcategoriaFinanca)
                {
                    SubcategoriaFinancaModel.Id = subcategoriaFinanca.Id;
                    SubcategoriaFinancaModel.NomeSubcategoria = subcategoriaFinanca.NomeSubcategoria;
                    SubcategoriaFinancaModel.CategoriaFinancaId = subcategoriaFinanca.CategoriaFinancaId;
                    SubcategoriaFinancaModel.NomeCategoria = subcategoriaFinanca.NomeCategoria;
                }
            });
            return _comandoDuploClickSubcategoriaFinanca;
        }
    }
}

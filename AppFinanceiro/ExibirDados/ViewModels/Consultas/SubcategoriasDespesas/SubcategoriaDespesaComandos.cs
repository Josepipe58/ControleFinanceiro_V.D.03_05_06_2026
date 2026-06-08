using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.ExibirDados.Models.Subcategorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Subcategorias;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.SubcategoriasDespesas;

public partial class SubcategoriaDespesaViewModel// SubcategoriaDespesaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarSubcategoriaDespesa;
    public ICommand ComandoAdicionarSubcategoriaDespesa
    {
        get
        {
            _comandoAdicionarSubcategoriaDespesa ??= new RelayCommand(param =>
            {
                SubcategoriaDespesaModel subcategoriaDespesaModel = new();
                subcategoriaDespesaModel = SubcategoriaDespesaModel;

                if (subcategoriaDespesaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaDespesaModel.NomeSubcategoria))
                {
                    try
                    {
                        SubcategoriaDespesaRepositorio subcategoriaDespesaRepositorio = new();
                        SubcategoriaDespesa subcategoriaDespesa = new()
                        {
                            NomeSubcategoria = subcategoriaDespesaModel.NomeSubcategoria,
                            CategoriaDespesaId = subcategoriaDespesaModel.CategoriaDespesaId
                        };
                        subcategoriaDespesaRepositorio.Adicionar(subcategoriaDespesa);
                        Mensagens.SucessoAoAdicionar(subcategoriaDespesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (subcategoriaDespesaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaDespesaModel.NomeSubcategoria))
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
            return _comandoAdicionarSubcategoriaDespesa;
        }
    }


    private ICommand _comandoEditarSubcategoriaDespesa;
    public ICommand ComandoEditarSubcategoriaDespesa
    {
        get
        {
            _comandoEditarSubcategoriaDespesa ??= new RelayCommand(param =>
            {
                SubcategoriaDespesaModel subcategoriaDespesaModel = new();
                subcategoriaDespesaModel = SubcategoriaDespesaModel;

                if (subcategoriaDespesaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaDespesaModel.NomeSubcategoria))
                {
                    try
                    {
                        SubcategoriaDespesaRepositorio subcategoriaDespesaRepositorio = new();
                        SubcategoriaDespesa subcategoriaDespesa = new()
                        {
                            Id = subcategoriaDespesaModel.Id,
                            NomeSubcategoria = subcategoriaDespesaModel.NomeSubcategoria,
                            CategoriaDespesaId = subcategoriaDespesaModel.CategoriaDespesaId
                        };
                        subcategoriaDespesaRepositorio.Editar(subcategoriaDespesa);
                        Mensagens.SucessoAoEditar(subcategoriaDespesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (subcategoriaDespesaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaDespesaModel.NomeSubcategoria))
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
            return _comandoEditarSubcategoriaDespesa;
        }
    }

    private ICommand _comandoExcluirSubcategoriaDespesa;
    public ICommand ComandoExcluirSubcategoriaDespesa
    {
        get
        {
            _comandoExcluirSubcategoriaDespesa ??= new RelayCommand(param =>
            {
                SubcategoriaDespesaModel subcategoriaDespesaModel = new();
                subcategoriaDespesaModel = SubcategoriaDespesaModel;

                if (subcategoriaDespesaModel.Id > 0 && !string.IsNullOrWhiteSpace(subcategoriaDespesaModel.NomeSubcategoria))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(subcategoriaDespesaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        LimparDados();
                        return;
                    }
                    try
                    {
                        SubcategoriaDespesaRepositorio subcategoriaDespesaRepositorio = new();
                        SubcategoriaDespesa subcategoriaDespesa = new()
                        {
                            Id = subcategoriaDespesaModel.Id
                        };
                        subcategoriaDespesaRepositorio.Excluir(subcategoriaDespesa);
                        Mensagens.SucessoAoExcluir(subcategoriaDespesa.Id);
                        LimparDados();
                    }
                    catch (Exception erro)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(erro, Mensagens.NomeDoMetodo);
                        return;
                    }
                }
                else if (subcategoriaDespesaModel.Id == 0 && !string.IsNullOrWhiteSpace(subcategoriaDespesaModel.NomeSubcategoria))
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
            return _comandoExcluirSubcategoriaDespesa;
        }
    }

    //Atualizar
    private ICommand _comandoAtualizarSubcategoriaDespesa;
    public ICommand ComandoAtualizarSubcategoriaDespesa
    {
        get
        {
            _comandoAtualizarSubcategoriaDespesa ??= new RelayCommand(param =>
            {
                SubcategoriaDespesaModel.NomeCategoria = CategoriaDespesaModel
                .ListaDeCategoriasDespesa[0].NomeCategoria;
                TextoPesquisa = string.Empty;
                LimparDados();
            });
            return _comandoAtualizarSubcategoriaDespesa;
        }
    }

    private ICommand _comandoDuploClickSubcategoriaDespesa;
    public ICommand ComandoDuploClickSubcategoriaDespesa
    {
        get
        {
            _comandoDuploClickSubcategoriaDespesa ??= new RelayCommand(param =>
            {
                if (param is SubcategoriaDespesa subcategoriaDespesa)
                {
                    SubcategoriaDespesaModel.Id = subcategoriaDespesa.Id;
                    SubcategoriaDespesaModel.NomeSubcategoria = subcategoriaDespesa.NomeSubcategoria;
                    SubcategoriaDespesaModel.CategoriaDespesaId = subcategoriaDespesa.CategoriaDespesaId;
                    SubcategoriaDespesaModel.NomeCategoria = subcategoriaDespesa.NomeCategoria;
                }
            });
            return _comandoDuploClickSubcategoriaDespesa;
        }
    }
}

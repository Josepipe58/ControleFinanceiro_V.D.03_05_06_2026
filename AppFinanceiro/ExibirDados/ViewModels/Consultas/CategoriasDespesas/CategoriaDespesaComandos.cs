using AppFinanceiro.AcessarDados.Entidades.Categorias;
using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Models.Categorias;
using AppFinanceiro.GerenciarDados;
using AppFinanceiro.GerenciarDados.Repositorios.Categorias;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.Consultas.CategoriasDespesas;

public partial class CategoriaDespesaViewModel//CategoriaDespesaComandos
{
    //OBSERVAÇÃO:Não mudar as instâncias e variáveis de lugar, porque senão vai dar
    //erro ao modificar a instância vinculada à interface do usuário.
    private ICommand _comandoAdicionarCategoriaDespesa;
    public ICommand ComandoAdicionarCategoriaDespesa
    {
        get
        {
            _comandoAdicionarCategoriaDespesa ??= new RelayCommand(param =>
            {
                CategoriaDespesaModel categoriaDespesaModel = new();
                categoriaDespesaModel = CategoriaDespesaModel;

                if (categoriaDespesaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaDespesaModel.NomeCategoria))
                {
                    try
                    {
                        CategoriaDespesaRepositorio categoriaDespesaRepositorio = new();
                        CategoriaDespesa categoriaDespesa = new()
                        {
                            NomeCategoria = categoriaDespesaModel.NomeCategoria
                        };
                        categoriaDespesaRepositorio.Adicionar(categoriaDespesa);
                        Mensagens.SucessoAoAdicionar(categoriaDespesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Adicionar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaDespesaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaDespesaModel.NomeCategoria))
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
            return _comandoAdicionarCategoriaDespesa;
        }
    }

    private ICommand _comandoEditarCategoriaDespesa;
    public ICommand ComandoEditarCategoriaDespesa
    {
        get
        {
            _comandoEditarCategoriaDespesa ??= new RelayCommand(param =>
            {
                CategoriaDespesaModel categoriaDespesaModel = new();
                categoriaDespesaModel = CategoriaDespesaModel;

                if (categoriaDespesaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaDespesaModel.NomeCategoria))
                {
                    try
                    {
                        CategoriaDespesaRepositorio categoriaDespesaRepositorio = new();
                        CategoriaDespesa categoriaDespesa = new()
                        {
                            Id = categoriaDespesaModel.Id,
                            NomeCategoria = categoriaDespesaModel.NomeCategoria,
                        };
                        categoriaDespesaRepositorio.Editar(categoriaDespesa);
                        Mensagens.SucessoAoEditar(categoriaDespesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Editar";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaDespesaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaDespesaModel.NomeCategoria))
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
            return _comandoEditarCategoriaDespesa;
        }
    }

    private ICommand _comandoExcluirCategoriaDespesa;
    public ICommand ComandoExcluirCategoriaDespesa
    {
        get
        {
            _comandoExcluirCategoriaDespesa ??= new RelayCommand(param =>
            {
                CategoriaDespesaModel categoriaDespesaModel = new();
                categoriaDespesaModel = CategoriaDespesaModel;

                if (categoriaDespesaModel.Id > 0 && !string.IsNullOrWhiteSpace(categoriaDespesaModel.NomeCategoria))
                {
                    MessageBoxResult resultado = Mensagens.ConfirmarExcluir(categoriaDespesaModel.Id);
                    if (resultado == MessageBoxResult.No)
                    {
                        return;
                    }
                    try
                    {
                        CategoriaDespesaRepositorio categoriaDespesaRepositorio = new();
                        CategoriaDespesa categoriaDespesa = new()
                        {
                            Id = categoriaDespesaModel.Id,
                            NomeCategoria = categoriaDespesaModel.NomeCategoria,
                        };
                        categoriaDespesaRepositorio.Excluir(categoriaDespesa);
                        Mensagens.SucessoAoExcluir(categoriaDespesa.Id);
                        LimparDados();
                    }
                    catch (Exception ex)
                    {
                        Mensagens.NomeDoMetodo = "Excluir";
                        Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
                    }
                }
                else if (categoriaDespesaModel.Id == 0 && !string.IsNullOrWhiteSpace(categoriaDespesaModel.NomeCategoria))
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
            return _comandoExcluirCategoriaDespesa;
        }
    }

    private ICommand _comandoAtualizarCategoriaDespesa;
    public ICommand ComandoAtualizarCategoriaDespesa
    {
        get
        {
            _comandoAtualizarCategoriaDespesa ??= new RelayCommand(param =>
            {
                LimparDados();
            });
            return _comandoAtualizarCategoriaDespesa;
        }
    }

    private ICommand _comandoDuploClickCategoriaDespesa;
    public ICommand ComandoDuploClickCategoriaDespesa
    {
        get
        {
            _comandoDuploClickCategoriaDespesa ??= new RelayCommand(param =>
            {
                if (param is CategoriaDespesa categoriaDespesa)
                {
                    CategoriaDespesaModel.Id = categoriaDespesa.Id;
                    CategoriaDespesaModel.NomeCategoria = categoriaDespesa.NomeCategoria;
                }
            });
            return _comandoDuploClickCategoriaDespesa;
        }
    }
}

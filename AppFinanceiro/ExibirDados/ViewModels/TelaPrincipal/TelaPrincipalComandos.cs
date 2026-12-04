using AppFinanceiro.ExibirDados.Comandos;
using AppFinanceiro.ExibirDados.Views;
using AppFinanceiro.ExibirDados.Views.Categorias;
using AppFinanceiro.ExibirDados.Views.Consultas;
using AppFinanceiro.ExibirDados.Views.Menus;
using AppFinanceiro.ExibirDados.Views.Relatorios;
using AppFinanceiro.ExibirDados.Views.Subcategorias;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace AppFinanceiro.ExibirDados.ViewModels.TelaPrincipal;
public partial class TelaPrincipalViewModel// TelaPrincipalComandos
{
    #region | Comandos dos Botões do Menu Lateral | 

    private ICommand _comandoPaginaInicial;
    public ICommand ComandoPaginaInicial
    {
        get
        {
            if (_comandoPaginaInicial == null)
            {
                _comandoPaginaInicial = new RelayCommand(param =>
                {
                    TelaControleUsuario = new PaginaInicialView();
                });
            }
            return _comandoPaginaInicial;
        }
    }

    private ICommand _comandoDespesa;
    public ICommand ComandoDespesa
    {
        get
        {
            _comandoDespesa ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new DespesaView();
            });
            return _comandoDespesa;
        }
    }

    private ICommand _comandoPoupanca;
    public ICommand ComandoPoupanca
    {
        get
        {
            _comandoPoupanca ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new PoupancaView();
            });
            return _comandoPoupanca;
        }
    }

    private ICommand _comandoReceita;
    public ICommand ComandoReceita
    {
        get
        {
            _comandoReceita ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new ReceitaView();
            });
            return _comandoReceita;
        }
    }

    private ICommand _comandoInvestimento;
    public ICommand ComandoInvestimento
    {
        get
        {
            _comandoInvestimento ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new InvestimentoView();
            });
            return _comandoInvestimento;
        }
    }

    private ICommand _comandoAposentadoria;
    public ICommand ComandoAposentadoria
    {
        get
        {
            _comandoAposentadoria ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new AposentadoriaView();
            });
            return _comandoAposentadoria;
        }
    }

    private ICommand _comandoSubMenuDeCategoriasESubcategorias;
    public ICommand ComandoSubMenuDeCategoriasESubcategorias
    {
        get
        {
            _comandoSubMenuDeCategoriasESubcategorias ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new CategoriasESubcategorias();
            });
            return _comandoSubMenuDeCategoriasESubcategorias;
        }
    }

    private ICommand _comandoSubMenuDeRelatoriosEConsultas;
    public ICommand ComandoSubMenuDeRelatoriosEConsultas
    {
        get
        {
            _comandoSubMenuDeRelatoriosEConsultas ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new RelatoriosEConsultas();
            });
            return _comandoSubMenuDeRelatoriosEConsultas;
        }
    }

    private ICommand _comandoFiltrarAno;
    public ICommand ComandoFiltrarAno
    {
        get
        {
            _comandoFiltrarAno ??= new RelayCommand(param =>
            {
                TelaControleUsuario = new FiltrarAnoView();
            });
            return _comandoFiltrarAno;
        }
    }

    private ICommand _comandoBancoDados;
    public ICommand ComandoBancoDados
    {
        get
        {
            _comandoBancoDados ??= new RelayCommand(param =>
            {
                Process.Start("C:\\Program Files (x86)\\Microsoft SQL Server Management Studio 20\\Common7\\IDE\\Ssms.exe");
            });
            return _comandoBancoDados;
        }
    }

    private ICommand _comandoSairAplicativo;
    public ICommand ComandoSairAplicativo
    {
        get
        {
            _comandoSairAplicativo ??= new RelayCommand(param =>
            {
                Application.Current.Shutdown();
            });
            return _comandoSairAplicativo;
        }
    }
    #endregion

    #region | Comandos de Voltar Para o Menu De Consultas e Relatórios |

    private ICommand _comandoVoltarParaSubMenuDeRelatoriosEConsultas;
    public ICommand ComandoVoltarParaSubMenuDeRelatoriosEConsultas
    {
        get
        {
            if (_comandoVoltarParaSubMenuDeRelatoriosEConsultas == null)
            {
                _comandoVoltarParaSubMenuDeRelatoriosEConsultas =
                    new RelayCommand(param =>
                    {
                        TelaControleUsuario = new RelatoriosEConsultas();
                    });
            }
            return _comandoVoltarParaSubMenuDeRelatoriosEConsultas;
        }
    }

    private ICommand _comandoVoltarParaSubMenuDeCategoriasESubcategorias;
    public ICommand ComandoVoltarParaSubMenuDeCategoriasESubcategorias
    {
        get
        {
            if (_comandoVoltarParaSubMenuDeCategoriasESubcategorias == null)
            {
                _comandoVoltarParaSubMenuDeCategoriasESubcategorias =
                    new RelayCommand(param =>
                    {
                        TelaControleUsuario = new CategoriasESubcategorias();
                    });
            }
            return _comandoVoltarParaSubMenuDeCategoriasESubcategorias;
        }
    }
    #endregion

    #region | Comandos de Categorias e Subcategorias |

    private ICommand _comandoCategoria;
    public ICommand ComandoCategoria
    {
        get
        {
            if (_comandoCategoria == null)
            {
                _comandoCategoria = new RelayCommand(param =>
                {
                    TelaControleUsuario = new CategoriaView();
                });
            }
            return _comandoCategoria;
        }
    }

    private ICommand _comandoSubcategoria;
    public ICommand ComandoSubcategoria
    {
        get
        {
            if (_comandoSubcategoria == null)
            {
                _comandoSubcategoria = new RelayCommand(param =>
                {
                    TelaControleUsuario = new SubcategoriaView();
                });
            }
            return _comandoSubcategoria;
        }
    }

    private ICommand _comandoCategoriasDespesa;
    public ICommand ComandoCategoriasDespesa
    {
        get
        {
            if (_comandoCategoriasDespesa == null)
            {
                _comandoCategoriasDespesa = new RelayCommand(param =>
                {
                    TelaControleUsuario = new CategoriaDespesaView();
                });
            }
            return _comandoCategoriasDespesa;
        }
    }

    private ICommand _comandoSubcategoriasDespesa;
    public ICommand ComandoSubcategoriasDespesa
    {
        get
        {
            if (_comandoSubcategoriasDespesa == null)
            {
                _comandoSubcategoriasDespesa = new RelayCommand(param =>
                {
                    TelaControleUsuario = new SubcategoriaDespesaView();
                });
            }
            return _comandoSubcategoriasDespesa;
        }
    }

    private ICommand _comandoCategoriasFinanca;
    public ICommand ComandoCategoriasFinanca
    {
        get
        {
            if (_comandoCategoriasFinanca == null)
            {
                _comandoCategoriasFinanca = new RelayCommand(param =>
                {
                    TelaControleUsuario = new CategoriaFinancaView();
                });
            }
            return _comandoCategoriasFinanca;
        }
    }

    private ICommand _comandoSubcategoriasFinanca;
    public ICommand ComandoSubcategoriasFinanca
    {
        get
        {
            if (_comandoSubcategoriasFinanca == null)
            {
                _comandoSubcategoriasFinanca = new RelayCommand(param =>
                {
                    TelaControleUsuario = new SubcategoriaFinancaView();
                });
            }
            return _comandoSubcategoriasFinanca;
        }
    }
    #endregion

    #region | Relatórios de Despesas, Poupanças, Investimentos e Receitas |

    private ICommand _comandoRelatorioDespesas;
    public ICommand ComandoRelatorioDespesas
    {
        get
        {
            if (_comandoRelatorioDespesas == null)
            {
                _comandoRelatorioDespesas = new RelayCommand(param =>
                {
                    TelaControleUsuario = new RelatorioDespesaView();
                });
            }
            return _comandoRelatorioDespesas;
        }
    }

    private ICommand _comandoRelatorioPoupanca;
    public ICommand ComandoRelatorioPoupanca
    {
        get
        {
            if (_comandoRelatorioPoupanca == null)
            {
                _comandoRelatorioPoupanca = new RelayCommand(param =>
                {
                    TelaControleUsuario = new RelatorioPoupancaView();
                });
            }
            return _comandoRelatorioPoupanca;
        }
    }

    private ICommand _comandoRelatorioInvestimentos;
    public ICommand ComandoRelatorioInvestimentos
    {
        get
        {
            if (_comandoRelatorioInvestimentos == null)
            {
                _comandoRelatorioInvestimentos = new RelayCommand(param =>
                {
                    TelaControleUsuario = new RelatorioInvestimentoView();
                });
            }
            return _comandoRelatorioInvestimentos;
        }
    }

    private ICommand _comandoRelatorioReceitas;
    public ICommand ComandoRelatorioReceitas
    {
        get
        {
            if (_comandoRelatorioReceitas == null)
            {
                _comandoRelatorioReceitas = new RelayCommand(param =>
                {
                    TelaControleUsuario = new RelatorioReceitaView();
                });
            }
            return _comandoRelatorioReceitas;
        }
    }
    #endregion

    #region | Consultas de Despesas e Finanças |

    private ICommand _comandoConsultarDespesas;
    public ICommand ComandoConsultarDespesas
    {
        get
        {
            if (_comandoConsultarDespesas == null)
            {
                _comandoConsultarDespesas = new RelayCommand(param =>
                {
                    TelaControleUsuario = new ConsultarDespesaView();
                });
            }
            return _comandoConsultarDespesas;
        }
    }

    private ICommand _comandoConsultarFinancas;
    public ICommand ComandoConsultarFinancas
    {
        get
        {
            if (_comandoConsultarFinancas == null)
            {
                _comandoConsultarFinancas = new RelayCommand(param =>
                {
                    TelaControleUsuario = new ConsultarFinancaView();
                });
            }
            return _comandoConsultarFinancas;
        }
    }
    #endregion    
}

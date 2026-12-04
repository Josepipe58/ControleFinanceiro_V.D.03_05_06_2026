using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.AcessarDados.Entidades.Categorias;
using AppFinanceiro.AcessarDados.Entidades.Subcategorias;
using Microsoft.EntityFrameworkCore;

namespace AppFinanceiro.AcessarDados;

public class Contexto : DbContext
{
    public Contexto() { }

    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public virtual DbSet<FiltrarAno> TFiltrarAno { get; set; }
    public virtual DbSet<Aposentadoria> TAposentadoria { get; set; }
    public virtual DbSet<FiltrarCategoria> TFiltrarCategoria { get; set; }
    public virtual DbSet<Categoria> TCategoria { get; set; }
    public virtual DbSet<Subcategoria> TSubcategoria { get; set; }
    public virtual DbSet<CategoriaDespesa> TCategoriaDespesa { get; set; }
    public virtual DbSet<SubcategoriaDespesa> TSubcategoriaDespesa { get; set; }
    public virtual DbSet<CategoriaFinanca> TCategoriaFinanca { get; set; }
    public virtual DbSet<SubcategoriaFinanca> TSubcategoriaFinanca { get; set; }
    public virtual DbSet<Despesa> TDespesa { get; set; }
    public virtual DbSet<Poupanca> TPoupanca { get; set; }
    public virtual DbSet<Receita> TReceita { get; set; }
    public virtual DbSet<Investimento> TInvestimento { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        //Permite sobrescrever a conexão (ambiente/CI) sem recompilar o aplicativo.
        string stringDeConexao =
            Environment.GetEnvironmentVariable("CONTROLE_FINANCEIRO_CONNECTIONSTRING")
            ?? "Data Source = JOSEPIPE-PC\\FINANCEIRO; Initial Catalog = ControleFinanceiro;" +
               "Integrated Security = True; TrustServerCertificate=True";

        optionsBuilder.UseSqlServer(stringDeConexao);
    }
}

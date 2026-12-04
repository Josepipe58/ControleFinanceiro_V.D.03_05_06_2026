namespace AppFinanceiro.GerenciarDados.Listas;

/// <summary>
/// Valores mensais de receitas e despesas usados no gráfico de evolução.
/// Índice 0 = Janeiro ... índice 11 = Dezembro.
/// </summary>
public class EvolucaoMensal
{
    public decimal[] Receitas { get; } = new decimal[12];
    public decimal[] Despesas { get; } = new decimal[12];
}

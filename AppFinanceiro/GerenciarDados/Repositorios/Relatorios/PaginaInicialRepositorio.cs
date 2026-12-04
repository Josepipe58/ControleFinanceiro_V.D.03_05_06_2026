using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;
using AppFinanceiro.GerenciarDados.Repositorios.Consultas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

/// <summary>
/// Consultas de agrupamento usadas pelos gráficos da página inicial.
/// As exceções não são tratadas aqui: a tela registra e avisa o usuário.
/// </summary>
public static class PaginaInicialRepositorio
{
    private static readonly string[] categoriasDeSaldoInicial =
        ["Saldo da Carteira", "Saldo Anterior da Carteira"];

    /// <summary>
    /// Despesas do ano agrupadas por categoria, somando as despesas lançadas
    /// diretamente e as despesas pagas pela poupança.
    /// </summary>
    public static List<ValorPorCategoria> ObterDespesasPorCategoria(int ano)
    {
        using var contexto = new Contexto();

        var despesas = contexto.TDespesa
            .Where(d => d.Data.Year == ano)
            .GroupBy(d => d.NomeCategoria)
            .Select(g => new ValorPorCategoria
            {
                Nome = g.Key,
                Valor = g.Sum(x => x.Valor),
            })
            .ToList();

        var despesasDaPoupanca = contexto.TPoupanca
            .Where(p => p.Data.Year == ano && p.Tipo == "Despesa")
            .GroupBy(p => p.NomeCategoria)
            .Select(g => new ValorPorCategoria
            {
                Nome = g.Key,
                Valor = g.Sum(x => x.Valor),
            })
            .ToList();

        return CombinarPorNome(despesas, despesasDaPoupanca);
    }

    /// <summary>
    /// Receitas do ano agrupadas por subcategoria. Os saldos iniciais de
    /// carteira ficam de fora para não distorcer a composição da renda.
    /// </summary>
    public static List<ValorPorCategoria> ObterReceitasPorSubcategoria(int ano)
    {
        using var contexto = new Contexto();

        return contexto.TReceita
            .Where(r => r.Data.Year == ano && !categoriasDeSaldoInicial.Contains(r.NomeCategoria))
            .GroupBy(r => r.NomeSubcategoria)
            .Select(g => new ValorPorCategoria
            {
                Nome = g.Key,
                Valor = g.Sum(x => x.Valor),
            })
            .Where(x => x.Valor > 0)
            .OrderByDescending(x => x.Valor)
            .ToList();
    }

    /// <summary>
    /// Receitas e despesas de cada mês do ano, para o gráfico de evolução.
    /// </summary>
    public static EvolucaoMensal ObterEvolucaoMensal(int ano)
    {
        using var contexto = new Contexto();
        var evolucao = new EvolucaoMensal();

        var receitas = contexto.TReceita
            .Where(r => r.Data.Year == ano && !categoriasDeSaldoInicial.Contains(r.NomeCategoria))
            .GroupBy(r => r.Data.Month)
            .Select(g => new { Mes = g.Key, Total = g.Sum(x => x.Valor) })
            .ToList();

        foreach (var item in receitas)
            evolucao.Receitas[item.Mes - 1] = item.Total;

        var despesas = contexto.TDespesa
            .Where(d => d.Data.Year == ano)
            .GroupBy(d => d.Data.Month)
            .Select(g => new { Mes = g.Key, Total = g.Sum(x => x.Valor) })
            .ToList();

        foreach (var item in despesas)
            evolucao.Despesas[item.Mes - 1] += item.Total;

        var despesasDaPoupanca = contexto.TPoupanca
            .Where(p => p.Data.Year == ano && p.Tipo == "Despesa")
            .GroupBy(p => p.Data.Month)
            .Select(g => new { Mes = g.Key, Total = g.Sum(x => x.Valor) })
            .ToList();

        foreach (var item in despesasDaPoupanca)
            evolucao.Despesas[item.Mes - 1] += item.Total;

        return evolucao;
    }

    /// <summary>
    /// Saldo do ano por destino. Só entram valores positivos, pois uma fatia
    /// de pizza não representa saldo negativo.
    /// </summary>
    public static List<ValorPorCategoria> ObterSaldoPorDestino(int ano)
    {
        var saldo = new SaldoFinanceiroRepositorio();

        var valores = new List<ValorPorCategoria>
        {
            new() { Nome = "Carteira", Valor = saldo.ObterSaldoDaCarteira(ano) },
            new() { Nome = "Poupança", Valor = saldo.ObterSaldoDaPoupanca(ano) },
            new() { Nome = "Investimentos", Valor = saldo.ObterSaldoDeInvestimento(ano) },
        };

        return [.. valores.Where(v => v.Valor > 0).OrderByDescending(v => v.Valor)];
    }

    private static List<ValorPorCategoria> CombinarPorNome(
        IEnumerable<ValorPorCategoria> primeiraLista,
        IEnumerable<ValorPorCategoria> segundaLista)
    {
        return [.. primeiraLista
            .Concat(segundaLista)
            .GroupBy(x => x.Nome)
            .Select(g => new ValorPorCategoria
            {
                Nome = g.Key,
                Valor = g.Sum(x => x.Valor),
            })
            .Where(x => x.Valor > 0)
            .OrderByDescending(x => x.Valor)];
    }
}

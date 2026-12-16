using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using Microsoft.EntityFrameworkCore;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

/// <summary>
/// Consultas de saldo. Cada método usa um <see cref="Contexto"/> próprio,
/// garantindo que a conexão seja liberada ao final da consulta.
/// As exceções não são tratadas aqui: a camada de tela registra e avisa o usuário.
/// </summary>
public class SaldoFinanceiroRepositorio
{
    private static readonly string[] despesaDebito = { "Despesa", "Débito" };
    private static readonly string[] rendaCreditosPoupanca = { "Receita", "Créditos da Poupança" };
    private static readonly string[] saldoJurosDepositos = { "Saldo Anterior de Investimentos", "Juros de Investimentos", "Depósito" };

    public decimal ObterSaldoDaCarteira(int? ano)
    {
        using Contexto contexto = new();

        IQueryable<Despesa> consultaDespesa = contexto.TDespesa.AsNoTracking();
        if (ano.HasValue)
            consultaDespesa = consultaDespesa.Where(x => x.Data.Year == ano.Value);

        IQueryable<Poupanca> consultaPoupanca = contexto.TPoupanca.AsNoTracking();
        if (ano.HasValue)
            consultaPoupanca = consultaPoupanca.Where(x => x.Data.Year == ano.Value);

        IQueryable<Receita> consultaReceita = contexto.TReceita.AsNoTracking();
        if (ano.HasValue)
            consultaReceita = consultaReceita.Where(x => x.Data.Year == ano.Value);

        var totalDespesas = consultaDespesa
            .Where(x => x.Tipo == "Despesa")
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var totalSaques = consultaPoupanca
            .Where(x => x.NomeSubcategoria == "Saque")
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var trocoDoPix = consultaPoupanca
            .Where(x => x.NomeSubcategoria == "Troco do Pix")
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var saldoAnteriorCarteira = consultaReceita
            .Where(x => x.NomeSubcategoria == "Saldo Anterior da Carteira")
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var saldoCarteira = saldoAnteriorCarteira + (totalSaques - trocoDoPix) - totalDespesas;
        return saldoCarteira;
    }

    public decimal ObterSaldoDaPoupanca(int? ano)
    {
        using Contexto contexto = new();

        IQueryable<Poupanca> consultaPoupanca = contexto.TPoupanca.AsNoTracking();
        if (ano.HasValue)
            consultaPoupanca = consultaPoupanca.Where(x => x.Data.Year == ano.Value);

        var saldoAnteriorPoupanca = consultaPoupanca
            .Where(x => x.NomeSubcategoria == "Saldo Anterior da Poupança")
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var receitas = consultaPoupanca
            .Where(x => rendaCreditosPoupanca.Contains(x.NomeCategoria))
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var despesasSaques = consultaPoupanca
            .Where(x => despesaDebito.Contains(x.Tipo))
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var saldoPoupanca = (saldoAnteriorPoupanca + receitas) - despesasSaques;
        return saldoPoupanca;
    }

    public decimal ObterSaldoDeInvestimento(int? ano)
    {
        using Contexto contexto = new();

        IQueryable<Investimento> consultaInvestimento = contexto.TInvestimento.AsNoTracking();
        if (ano.HasValue)
            consultaInvestimento = consultaInvestimento.Where(x => x.Data.Year == ano.Value);

        var saldoAnteriorJurosDepositos = consultaInvestimento
            .Where(x => saldoJurosDepositos.Contains(x.NomeSubcategoria))
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var saqueInvestimento = consultaInvestimento
            .Where(x => x.NomeSubcategoria == "Saque")
            .Sum(x => (decimal?)x.Valor) ?? 0m;

        var saldoInvestimento = saldoAnteriorJurosDepositos - saqueInvestimento;
        return saldoInvestimento;
    }
}

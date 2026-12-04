using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioPoupancaRepositorio
{
    private static readonly string[] despesaDebito = ["Despesa", "Débito"];
    private static readonly string[] creditoReceita = ["Crédito", "Receita"];
    private static readonly string[] rendaCreditosPoupanca = ["Renda", "Créditos da Poupança"];
    private static readonly string[] rendaCreditosInvestimento = ["Renda de Investimentos", "Créditos de Investimentos"];

    public static ListaDeValoresMesAno RelatorioDoSaldoTotalDaPoupancaReceitasEInvestimentos(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal SaldoAnteriorDoMes(int mes) =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior" && p.Data.Month == mes).Select(p => p.Valor).Sum() +
            contexto.TInvestimento.Where(i => i.Data.Year == ano && i.Tipo == "Saldo Anterior" && i.Data.Month == mes).Select(i => i.Valor).Sum();

        decimal EntradasDoMes(int mes) =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == mes).Select(p => p.Valor).Sum() +
            contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == mes).Select(i => i.Valor).Sum();

        decimal SaidasDoMes(int mes) =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == mes).Select(p => p.Valor).Sum() +
            contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == mes).Select(i => i.Valor).Sum();

        decimal saldoAcumulado = 0m;
        meses.Preencher(mes =>
        {
            saldoAcumulado += (mes <= 2 ? SaldoAnteriorDoMes(mes) : 0m) + EntradasDoMes(mes) - SaidasDoMes(mes);
            return saldoAcumulado;
        });

        meses.TotalAno = meses.Dezembro;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDoSaldoTotalDaPoupanca(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal SaldoAnteriorDoMes(int mes) =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior" && p.Data.Month == mes).Select(p => p.Valor).Sum();

        decimal EntradasDoMes(int mes) =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == mes).Select(p => p.Valor).Sum();

        decimal SaidasDoMes(int mes) =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == mes).Select(p => p.Valor).Sum();

        decimal saldoAcumulado = 0m;
        meses.Preencher(mes =>
        {
            saldoAcumulado += (mes <= 2 ? SaldoAnteriorDoMes(mes) : 0m) + EntradasDoMes(mes) - SaidasDoMes(mes);
            return saldoAcumulado;
        });

        meses.TotalAno = meses.Dezembro;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDosJurosDaPoupanca(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TPoupanca
                .Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == mes)
                .Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TPoupanca
                .Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança")
                .Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDosRendimentosEntreDepositosJurosESaques(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && creditoReceita.Contains(p.Tipo) && p.Data.Month == mes).Select(p => p.Valor).Sum() -
            (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == mes).Select(p => p.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum()));

        meses.TotalAno =
            contexto.TPoupanca.Where(p => p.Data.Year == ano && creditoReceita.Contains(p.Tipo)).Select(p => p.Valor).Sum() -
            (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito").Select(p => p.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum());

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDePagamentosETranferencias(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }
}

using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioInvestimentoRepositorio
{
    private static readonly string[] saldoDeInvestimento = ["Saldo Anterior de Investimentos", "Juros de Investimentos", "Depósito"];
    private static readonly string[] jurosInvestimentoDeposito = ["Juros de Investimentos", "Depósito"];

    public static ListaDeValoresMesAno RelatorioDoSaldoTotalDeInvestimentos(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal EntradasDoMes(int mes)
        {
            string[] subcategorias = mes <= 2 ? saldoDeInvestimento : jurosInvestimentoDeposito;
            return contexto.TInvestimento
                .Where(i => i.Data.Year == ano && subcategorias.Contains(i.NomeSubcategoria) && i.Data.Month == mes)
                .Select(i => i.Valor).Sum();
        }

        decimal SaidasDoMes(int mes) =>
            contexto.TInvestimento
                .Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == mes)
                .Select(i => i.Valor).Sum();

        decimal saldoAcumulado = 0m;
        meses.Preencher(mes =>
        {
            saldoAcumulado += EntradasDoMes(mes) - SaidasDoMes(mes);
            return saldoAcumulado;
        });

        meses.TotalAno = meses.Dezembro;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDosJurosDeInvestimentos(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TInvestimento
                .Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == mes)
                .Select(i => i.Valor).Sum());

        meses.TotalAno =
            contexto.TInvestimento
                .Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos")
                .Select(i => i.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDeJurosDaPoupancaEInvestimentos(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos").Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança").Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }
}

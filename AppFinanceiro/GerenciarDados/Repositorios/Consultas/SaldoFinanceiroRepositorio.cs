using AppFinanceiro.AcessarDados;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

public class SaldoFinanceiroRepositorio
{
    private static readonly string[] despesaDebito = { "Despesa", "Débito" };
    private static readonly string[] rendaCreditosPoupanca = { "Renda", "Créditos da Poupança" };
    private static readonly string[] saldoJurosEDepositos = { "Saldo Anterior de Investimentos", "Juros de Investimentos", "Depósito" };

    public static double ObterSaldoDaCarteira(int ano)
    {
        try
        {
            using var contexto = new Contexto();
            var saldoDaCarteira =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Saldo da Carteira").Select(r => r.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda").Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque").Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque").Select(i => i.Valor).Sum() -

                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Tipo == "Despesa").Select(d => d.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Depósito").Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            return Convert.ToDouble(saldoDaCarteira);
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSaldoDaCarteira";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return 0;
        }
    }

    public static double ObterSaldoDaPoupanca(int ano)
    {
        try
        {
            using var contexto = new Contexto();
            var saldoDaPoupanca =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior").Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo)).Select(p => p.Valor).Sum();

            return Convert.ToDouble(saldoDaPoupanca);
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSaldoDaPoupanca";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return 0;
        }
    }

    public static double ObterSaldoDeInvestimento(int ano)
    {
        try
        {
            using var contexto = new Contexto();
            var saldoDeInvestimento =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && saldoJurosEDepositos.Contains(i.NomeSubcategoria)).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque").Select(i => i.Valor).Sum();

            return Convert.ToDouble(saldoDeInvestimento);
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterSaldoDeInvestimento";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return 0;
        }
    }
}

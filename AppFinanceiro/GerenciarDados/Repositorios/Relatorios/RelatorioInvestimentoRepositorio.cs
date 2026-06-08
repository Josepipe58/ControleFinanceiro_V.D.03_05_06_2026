using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioInvestimentoRepositorio
{
    private static readonly string[] saldoDeInvestimento = ["Saldo Anterior de Investimentos", "Juros de Investimentos", "Depósito"];
    private static readonly string[] jurosInvestimentoDeposito = ["Juros de Investimentos", "Depósito"];

    public static ListaDeValoresMesAno RelatorioDoSaldoTotalDeInvestimentos(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && saldoDeInvestimento.Contains(i.NomeSubcategoria) && i.Data.Month == 1).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 1).Select(i => i.Valor).Sum();

            meses.Fevereiro = meses.Janeiro +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && saldoDeInvestimento.Contains(i.NomeSubcategoria) && i.Data.Month == 2).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 2).Select(i => i.Valor).Sum();

            meses.Marco = meses.Fevereiro +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 3).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 3).Select(i => i.Valor).Sum();

            meses.Abril = meses.Marco +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 4).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 4).Select(i => i.Valor).Sum();

            meses.Maio = meses.Abril +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 5).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 5).Select(i => i.Valor).Sum();

            meses.Junho = meses.Maio +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 6).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 6).Select(i => i.Valor).Sum();

            meses.Julho = meses.Junho +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 7).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 7).Select(i => i.Valor).Sum();

            meses.Agosto = meses.Julho +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 8).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 8).Select(i => i.Valor).Sum();

            meses.Setembro = meses.Agosto +
                 contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 9).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 9).Select(i => i.Valor).Sum();

            meses.Outubro = meses.Setembro +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 10).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 10).Select(i => i.Valor).Sum();

            meses.Novembro = meses.Outubro +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 11).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 11).Select(i => i.Valor).Sum();

            meses.Dezembro = meses.Novembro +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && jurosInvestimentoDeposito.Contains(i.NomeSubcategoria) && i.Data.Month == 12).Select(i => i.Valor).Sum() -
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 12).Select(i => i.Valor).Sum();

            meses.TotalAno = meses.Dezembro;

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDoSaldoTotalDeInvestimentos";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDosJurosDeInvestimentos(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 1).Select(i => i.Valor).Sum();
            meses.Fevereiro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 2).Select(i => i.Valor).Sum();
            meses.Marco =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 3).Select(i => i.Valor).Sum();
            meses.Abril =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 4).Select(i => i.Valor).Sum();
            meses.Maio =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 5).Select(i => i.Valor).Sum();
            meses.Junho =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 6).Select(i => i.Valor).Sum();
            meses.Julho =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 7).Select(i => i.Valor).Sum();
            meses.Agosto =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 8).Select(i => i.Valor).Sum();
            meses.Setembro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 9).Select(i => i.Valor).Sum();
            meses.Outubro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 10).Select(i => i.Valor).Sum();
            meses.Novembro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 11).Select(i => i.Valor).Sum();
            meses.Dezembro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 12).Select(i => i.Valor).Sum();
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos").Select(i => i.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDosJurosDeInvestimentos";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDeJurosDaPoupancaEInvestimentos(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 1).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 2).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 3).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 4).Select(i => i.Valor).Sum() +
                 contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 5).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 6).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 7).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 8).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 9).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 10).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 11).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos" && i.Data.Month == 12).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Juros de Investimentos").Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança").Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeJurosDaPoupancaEInvestimentos";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}

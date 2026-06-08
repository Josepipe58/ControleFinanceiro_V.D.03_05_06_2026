using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioPoupancaRepositorio
{
    private static readonly string[] despesaDebito = ["Despesa", "Débito"];
    private static readonly string[] rendaCreditosPoupanca = ["Renda", "Créditos da Poupança"];
    private static readonly string[] rendaCreditosInvestimento = ["Renda de Investimentos", "Créditos de Investimentos"];

    public static ListaDeValoresMesAno RelatorioDoSaldoTotalDaPoupancaReceitasEInvestimentos(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior" && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.Tipo == "Saldo Anterior" && i.Data.Month == 1).Select(i => i.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 1).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 1).Select(i => i.Valor).Sum());

            meses.Fevereiro =
                meses.Janeiro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior" && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.Tipo == "Saldo Anterior" && i.Data.Month == 2).Select(i => i.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 2).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 2).Select(i => i.Valor).Sum());

            meses.Marco =
                meses.Fevereiro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 3).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 3).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 3).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 3).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 3).Select(i => i.Valor).Sum());


            meses.Abril =
                meses.Marco +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 4).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 4).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 4).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 4).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 4).Select(i => i.Valor).Sum());

            meses.Maio =
                meses.Abril +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 5).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 5).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 5).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 5).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 5).Select(i => i.Valor).Sum());

            meses.Junho =
                meses.Maio +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 6).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 6).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 6).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 6).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 6).Select(i => i.Valor).Sum());

            meses.Julho =
                meses.Junho +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 7).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 7).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 7).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 7).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 7).Select(i => i.Valor).Sum());

            meses.Agosto =
                meses.Julho +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 8).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 8).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 8).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 8).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 8).Select(i => i.Valor).Sum());

            meses.Setembro =
                meses.Agosto +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 9).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 9).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 9).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 9).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 9).Select(i => i.Valor).Sum());

            meses.Outubro =
                meses.Setembro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 10).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 10).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 10).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 10).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 10).Select(i => i.Valor).Sum());

            meses.Novembro =
                meses.Outubro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 11).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 11).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 11).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 11).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 11).Select(i => i.Valor).Sum());

            meses.Dezembro =
                meses.Novembro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 12).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && rendaCreditosInvestimento.Contains(i.NomeCategoria) && i.Data.Month == 12).Select(i => i.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 12).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 12).Select(p => p.Valor).Sum() +
                contexto.TInvestimento.Where(i => i.Data.Year == ano && i.NomeSubcategoria == "Saque" && i.Data.Month == 12).Select(i => i.Valor).Sum());

            meses.TotalAno = meses.Dezembro;

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDoSaldoTotalDaPoupancaReceitasEInvestimentos";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDoSaldoTotalDaPoupanca(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior" && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 1).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                meses.Janeiro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Saldo Anterior" && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 2).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                meses.Fevereiro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 3).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                meses.Marco +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 4).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                meses.Abril +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 5).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                meses.Maio +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 6).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                meses.Junho +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 7).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                meses.Julho +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 8).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                meses.Agosto +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 9).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 9).Select(p => p.Valor).Sum();

            meses.Outubro =
                meses.Setembro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 10).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 10).Select(p => p.Valor).Sum();

            meses.Novembro =
                meses.Outubro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 11).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 11).Select(p => p.Valor).Sum();

            meses.Dezembro =
                meses.Novembro +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 12).Select(p => p.Valor).Sum() -
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesaDebito.Contains(p.Tipo) && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno = meses.Dezembro;

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDoSaldoTotalDaPoupanca";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDosJurosDaPoupanca(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança" && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Juros da Poupança").Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDosJurosDaPoupanca";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDosRendimentosEntreDepositosJurosESaques(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 1).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 1).Select(p => p.Valor).Sum());

            meses.Fevereiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 2).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 2).Select(p => p.Valor).Sum());

            meses.Marco =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 3).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 3).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 3).Select(p => p.Valor).Sum());

            meses.Abril =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 4).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 4).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 4).Select(p => p.Valor).Sum());

            meses.Maio =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 5).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 5).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 5).Select(p => p.Valor).Sum());

            meses.Junho =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 6).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 6).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 6).Select(p => p.Valor).Sum());

            meses.Julho =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 7).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 7).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 7).Select(p => p.Valor).Sum());

            meses.Agosto =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 8).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 8).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 8).Select(p => p.Valor).Sum());

            meses.Setembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 9).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 9).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 9).Select(p => p.Valor).Sum());

            meses.Outubro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 10).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 10).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 10).Select(p => p.Valor).Sum());

            meses.Novembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 11).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 11).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 11).Select(p => p.Valor).Sum());

            meses.Dezembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo) && p.Data.Month == 12).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito" && p.Data.Month == 12).Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 12).Select(p => p.Valor).Sum());

            meses.TotalAno =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && new[] { "Crédito", "Receita" }.Contains(p.Tipo)).Select(p => p.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Débito").Select(p => p.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum());

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDosRendimentosEntreDepositosJurosESaques";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDePagamentosETranferencias(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDePagamentosETranferencias";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}

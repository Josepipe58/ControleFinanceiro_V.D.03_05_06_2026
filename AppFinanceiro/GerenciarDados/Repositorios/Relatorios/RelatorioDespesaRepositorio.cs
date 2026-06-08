using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioDespesaRepositorio
{
    private static readonly string[] despesasExtrasInformatica = ["Despesas Extra", "Informática"];
    private static readonly string[] caridadeDespExtrasInfo = ["Caridade", "Despesas Extra", "Informática"];

    public static ListaDeValoresMesAno RelatorioDeDespesasGerais(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 1 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 2 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 3 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 4 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 5 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 6 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 7 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 8 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 9 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 10 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 11 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 12 && p.Tipo == "Despesa").Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeDespesasGerais";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDeDespesasNormais(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 1 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 1 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Fevereiro =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 2 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 2 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Marco =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 3 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 3 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Abril =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 4 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 4 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Maio =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 5 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 5 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Junho =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 6 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 6 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Julho =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 7 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 7 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Agosto =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 8 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 8 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Setembro =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 9 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 9 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Outubro =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 10 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 10 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Novembro =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 11 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 11 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.Dezembro =
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 12 && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12 && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 12 && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            meses.TotalAno =
                (contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
                (contexto.TDespesa.Where(d => d.Data.Year == ano && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeDespesasNormais";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDeDespesasExtras(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 1 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 2 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Marco =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 3 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Abril =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 4 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Maio =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 5 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Junho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 6 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Julho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 7 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 8 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Setembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 9 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Outubro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 10 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Novembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 11 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.Dezembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12 && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 12 && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            meses.TotalAno =
                contexto.TDespesa.Where(d => d.Data.Year == ano && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeDespesasExtras";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDeDespesasDeCaridade(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                 contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                 contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 1 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 2 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 3 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 4 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 5 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 6 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 7 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 8 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 9 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 10 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                 contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 11 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12 && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == 12 && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeDespesasDeCaridade";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}

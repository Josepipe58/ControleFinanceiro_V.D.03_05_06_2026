using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioDespesaRepositorio
{
    private static readonly string[] despesasExtrasInformatica = ["Despesas Extra", "Informática"];
    private static readonly string[] caridadeDespExtrasInfo = ["Caridade", "Despesas Extra", "Informática"];

    public static ListaDeValoresMesAno RelatorioDeDespesasGerais(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == mes && p.Tipo == "Despesa").Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDeDespesasNormais(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal DespesasDoMes(int mes) =>
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == mes && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

        decimal DespesasExtrasDoMes(int mes) =>
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == mes && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

        meses.Preencher(mes => DespesasDoMes(mes) - DespesasExtrasDoMes(mes));

        meses.TotalAno =
            (contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum()) -
            (contexto.TDespesa.Where(d => d.Data.Year == ano && caridadeDespExtrasInfo.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && caridadeDespExtrasInfo.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDeDespesasExtras(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == mes && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.Data.Year == ano && despesasExtrasInformatica.Contains(d.NomeCategoria)).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && despesasExtrasInformatica.Contains(p.NomeCategoria)).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDeDespesasDeCaridade(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Data.Month == mes && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.NomeCategoria == "Caridade").Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Caridade").Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }
}

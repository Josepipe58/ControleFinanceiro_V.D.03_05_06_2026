using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.GerenciarDados.Listas;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

public class ConsultarFinancaRepositorio
{
    private static readonly string[] rendaCreditosPoupanca = ["Receita", "Créditos da Poupança"];
    private static readonly string[] rendaCreditosInvestimento = ["Receita de Investimentos", "Créditos de Investimentos"];

    public static ObservableCollection<Poupanca> ObterListaDeFinancas()
    {
        using var contexto = new Contexto();
        ObservableCollection<Poupanca> listaDePoupanca = [];
        var listaCombinada = contexto.TPoupanca.Select(p => new
        {
            p.Id,
            p.NomeCategoria,
            p.NomeSubcategoria,
            p.Valor,
            p.Tipo,
            p.Data,

        }).Union(contexto.TReceita.Where(r => r.NomeCategoria == "Saldo da Carteira").Select(r => new
        {
            r.Id,
            r.NomeCategoria,
            r.NomeSubcategoria,
            r.Valor,
            r.Tipo,
            r.Data,

        }).Union(contexto.TInvestimento.Select(i => new
        {
            i.Id,
            i.NomeCategoria,
            i.NomeSubcategoria,
            i.Valor,
            i.Tipo,
            i.Data,

        }))).ToList();

        foreach (var item in listaCombinada)
        {
            Poupanca poupanca = new()
            {
                Id = item.Id,
                NomeCategoria = item.NomeCategoria,
                NomeSubcategoria = item.NomeSubcategoria,
                Valor = item.Valor,
                Tipo = item.Tipo,
                Data = item.Data,
            };
            listaDePoupanca.Add(poupanca);
        }
        return [.. listaDePoupanca.Where(p => p.Tipo != "Despesa")
            .OrderByDescending(p => p.Data).ToList()];
    }

    public static ListaDeValoresMesAno ConsultarSaldoTotalDaPoupancaReceitasEInvestimentos(int ano)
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

    public static ListaDeValoresMesAno ConsultarPorCategoria(string nomeCategoria)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaESubcategoria(string nomeCategoria, string nomeSubcategoria)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
            && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria)
            .Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria)
            .Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaEMes(string nomeCategoria, string nomeSubcategoria, int mes)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
            && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Data.Month == mes).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaEAno(string nomeCategoria, string nomeSubcategoria, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
            && i.Data.Year == ano && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
            && i.Data.Year == ano).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Data.Year == ano).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaMesEAno(string nomeCategoria, string nomeSubcategoria, int mes, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
            && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaMesEAno(string nomeCategoria, int mes, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaEMes(string nomeCategoria, int mes)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaEAno(string nomeCategoria, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorMesEAno(int mes, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorMes(int mes)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }
}

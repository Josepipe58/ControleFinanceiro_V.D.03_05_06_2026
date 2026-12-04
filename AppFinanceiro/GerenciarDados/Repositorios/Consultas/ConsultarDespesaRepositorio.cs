using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.GerenciarDados.Listas;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

public static class ConsultarDespesaRepositorio
{
    public static ObservableCollection<Despesa> ObterListaDeDespesas()
    {
        using var contexto = new Contexto();
        ObservableCollection<Despesa> listaDeDespesa = [];
        var listaCombinada = contexto.TDespesa.Select(d => new
        {
            d.Id,
            d.NomeCategoria,
            d.NomeSubcategoria,
            d.Valor,
            d.Tipo,
            d.Data,

        }).Union(contexto.TPoupanca.Select(p => new
        {
            p.Id,
            p.NomeCategoria,
            p.NomeSubcategoria,
            p.Valor,
            p.Tipo,
            p.Data,

        })).Where(p => p.Tipo == "Despesa").ToList();

        foreach (var item in listaCombinada)
        {
            Despesa despesa = new()
            {
                Id = item.Id,
                NomeCategoria = item.NomeCategoria,
                NomeSubcategoria = item.NomeSubcategoria,
                Valor = item.Valor,
                Tipo = item.Tipo,
                Data = item.Data,
            };
            listaDeDespesa.Add(despesa);
        }
        return [.. listaDeDespesa.OrderByDescending(d => d.Data)];
    }

    public static ListaDeValoresMesAno ConsultarDespesasGeraisAnoAtual()
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();
        int ano = DateTime.Now.Year;

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoria(string nomeCategoria)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaESubcategoria(string nomeCategoria, string nomeSubcategoria)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
            && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria)
            .Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaEMes(string nomeCategoria, string nomeSubcategoria, int mes)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
            && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();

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
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
            && d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
            && d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaMesEAno(string nomeCategoria, string nomeSubcategoria, int mes, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
            && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
            && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
            .Select(p => p.Valor).Sum();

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
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();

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
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorMesEAno(int mes, int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        decimal valorDoMes =
            contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
            contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();

        meses[mes] = valorDoMes;
        meses.TotalAno = valorDoMes;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno ConsultarPorAno(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum());

        meses.TotalAno =
            contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }
}

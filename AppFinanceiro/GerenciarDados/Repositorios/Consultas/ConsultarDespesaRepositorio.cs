using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades.Consultas;
using AppFinanceiro.GerenciarDados.Listas;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

public static class ConsultarDespesaRepositorio
{
    const string TipoDespesa = "Despesa";

    /// <summary>
    /// Lista detalhada de despesas (TDespesa + TPoupanca com Tipo == "Despesa").
    /// Filtros opcionais são aplicados no banco. Chamada sem argumentos = sem filtro (traz tudo).
    /// Usa Concat (UNION ALL) e não Union (DISTINCT) para não eliminar linhas
    /// cujos Ids coincidam entre as duas tabelas.
    /// </summary>
    public static ObservableCollection<ConsultarDespesa> ObterListaDeDespesas(
        string nomeCategoria = null,
        string nomeSubcategoria = null,
        int? mes = null,
        int? ano = null)
    {
        try
        {
            bool filtrarCategoria = !string.IsNullOrWhiteSpace(nomeCategoria);
            bool filtrarSubcategoria = !string.IsNullOrWhiteSpace(nomeSubcategoria);

            using var contexto = new Contexto();
            var queryDespesa = contexto.TDespesa
                .AsNoTracking()
                .Where(d => (!filtrarCategoria || d.NomeCategoria == nomeCategoria)
                    && (!filtrarSubcategoria || d.NomeSubcategoria == nomeSubcategoria)
                    && (!mes.HasValue || d.Data.Month == mes.Value)
                    && (!ano.HasValue || d.Data.Year == ano.Value))
                .Select(d => new ConsultarDespesa
                {
                    Id = d.Id,
                    NomeCategoria = d.NomeCategoria,
                    NomeSubcategoria = d.NomeSubcategoria,
                    Valor = d.Valor,
                    Data = d.Data
                });

            var queryPoupanca = contexto.TPoupanca
                .AsNoTracking()
                .Where(p => p.Tipo == TipoDespesa
                    && (!filtrarCategoria || p.NomeCategoria == nomeCategoria)
                    && (!filtrarSubcategoria || p.NomeSubcategoria == nomeSubcategoria)
                    && (!mes.HasValue || p.Data.Month == mes.Value)
                    && (!ano.HasValue || p.Data.Year == ano.Value))
                .Select(p => new ConsultarDespesa
                {
                    Id = p.Id,
                    NomeCategoria = p.NomeCategoria,
                    NomeSubcategoria = p.NomeSubcategoria,
                    Valor = p.Valor,
                    Data = p.Data
                });

            return new ObservableCollection<ConsultarDespesa>(queryDespesa
                .Concat(queryPoupanca)
                .OrderByDescending(d => d.Data)
                .ToList());
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return [];
        }
    }

    /// <summary>
    /// Totais mensais + total do período em 2 queries (uma por tabela) com GROUP BY no banco.
    /// ano == null => todos os anos (sem filtro de ano).
    /// mes != null => preenche só o mês pedido; TotalAno = total do período filtrado.
    /// </summary>
    public static ListaValoresMesAno ConsultarTotais(
        string nomeCategoria = null,
        string nomeSubcategoria = null,
        int? mes = null,
        int? ano = null)
    {
        try
        {
            bool filtrarCategoria = !string.IsNullOrWhiteSpace(nomeCategoria);
            bool filtrarSubcategoria = !string.IsNullOrWhiteSpace(nomeSubcategoria);
            using var contexto = new Contexto();
            var baseDespesa = contexto.TDespesa
                .AsNoTracking()
                .Where(d => (!filtrarCategoria || d.NomeCategoria == nomeCategoria)
                    && (!filtrarSubcategoria || d.NomeSubcategoria == nomeSubcategoria)
                    && (!mes.HasValue || d.Data.Month == mes.Value)
                    && (!ano.HasValue || d.Data.Year == ano.Value));

            var basePoupanca = contexto.TPoupanca
                .AsNoTracking()
                .Where(p => p.Tipo == TipoDespesa
                    && (!filtrarCategoria || p.NomeCategoria == nomeCategoria)
                    && (!filtrarSubcategoria || p.NomeSubcategoria == nomeSubcategoria)
                    && (!mes.HasValue || p.Data.Month == mes.Value)
                    && (!ano.HasValue || p.Data.Year == ano.Value));

            var totaisDespesa = baseDespesa
                .GroupBy(d => d.Data.Month)
                .Select(g => new { Mes = g.Key, Total = g.Sum(x => x.Valor) })
                .ToList();

            var totaisPoupanca = basePoupanca
                .GroupBy(p => p.Data.Month)
                .Select(g => new { Mes = g.Key, Total = g.Sum(x => x.Valor) })
                .ToList();

            decimal[] valores = new decimal[13];
            foreach (var t in totaisDespesa)
                valores[t.Mes] += t.Total;
            foreach (var t in totaisPoupanca)
                valores[t.Mes] += t.Total;

            Meses meses = new()
            {
                Janeiro = valores[1],
                Fevereiro = valores[2],
                Marco = valores[3],
                Abril = valores[4],
                Maio = valores[5],
                Junho = valores[6],
                Julho = valores[7],
                Agosto = valores[8],
                Setembro = valores[9],
                Outubro = valores[10],
                Novembro = valores[11],
                Dezembro = valores[12],
                TotalAno = valores.Sum()
            };

            return [meses];
        }
        catch (Exception ex)
        {
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex);
            return [];
        }
    }

    // ---- Wrappers de compatibilidade (delegam ao método unificado) ----

    public static ListaValoresMesAno ConsultarDespesasGeraisAnoAtual()
        => ConsultarTotais(ano: DateTime.Now.Year);

    public static ListaValoresMesAno ConsultarPorCategoria(string nomeCategoria)
        => ConsultarTotais(nomeCategoria: nomeCategoria);

    public static ListaValoresMesAno ConsultarPorCategoriaESubcategoria(string nomeCategoria, string nomeSubcategoria)
        => ConsultarTotais(nomeCategoria: nomeCategoria, nomeSubcategoria: nomeSubcategoria);

    public static ListaValoresMesAno ConsultarPorCategoriaSubcategoriaEMes(string nomeCategoria, string nomeSubcategoria, int mes)
        => ConsultarTotais(nomeCategoria: nomeCategoria, nomeSubcategoria: nomeSubcategoria, mes: mes);

    public static ListaValoresMesAno ConsultarPorCategoriaSubcategoriaEAno(string nomeCategoria, string nomeSubcategoria, int ano)
        => ConsultarTotais(nomeCategoria: nomeCategoria, nomeSubcategoria: nomeSubcategoria, ano: ano);

    public static ListaValoresMesAno ConsultarPorCategoriaSubcategoriaMesEAno(string nomeCategoria, string nomeSubcategoria, int mes, int ano)
        => ConsultarTotais(nomeCategoria: nomeCategoria, nomeSubcategoria: nomeSubcategoria, mes: mes, ano: ano);

    public static ListaValoresMesAno ConsultarPorCategoriaMesEAno(string nomeCategoria, int mes, int ano)
        => ConsultarTotais(nomeCategoria: nomeCategoria, mes: mes, ano: ano);

    public static ListaValoresMesAno ConsultarPorCategoriaEMes(string nomeCategoria, int mes)
        => ConsultarTotais(nomeCategoria: nomeCategoria, mes: mes);

    public static ListaValoresMesAno ConsultarPorCategoriaEAno(string nomeCategoria, int ano)
        => ConsultarTotais(nomeCategoria: nomeCategoria, ano: ano);

    public static ListaValoresMesAno ConsultarPorMesEAno(int mes, int ano)
        => ConsultarTotais(nomeCategoria: null, mes: mes, ano: ano);

    public static ListaValoresMesAno ConsultarPorMes(int mes)
        => ConsultarTotais(nomeCategoria: null, mes: mes, ano: 0);

    public static ListaValoresMesAno ConsultarPorAno(int ano)
        => ConsultarTotais(nomeCategoria: null, mes: 0, ano: ano);
}

using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.GerenciarDados.Listas;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

public class ConsultarFinancaRepositorio
{
    private static readonly string[] rendaCreditosPoupanca = ["Renda", "Créditos da Poupança"];
    private static readonly string[] rendaCreditosInvestimento = ["Renda de Investimentos", "Créditos de Investimentos"];

    public static ObservableCollection<Poupanca> ObterListaDeFinancas()
    {
        try
        {
            using (var contexto = new Contexto())
            {
                ObservableCollection<Poupanca> listaDePoupanca = [];
                var listaCombinada = contexto.TPoupanca.Select(p => new
                {
                    p.Id,
                    p.NomeCategoria,
                    p.NomeSubcategoria,
                    p.Valor,
                    p.Tipo,
                    p.Data,

                }).Union(contexto.TInvestimento.Select(i => new
                {
                    i.Id,
                    i.NomeCategoria,
                    i.NomeSubcategoria,
                    i.Valor,
                    i.Tipo,
                    i.Data,

                })).ToList();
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
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListaDeFinancas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarSaldoTotalDaPoupancaReceitasEInvestimentos(int ano)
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

    public static ListaDeValoresMesAno ConsultarPorCategoria(string nomeCategoria)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();

            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 1).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 2).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 3).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 4).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 5).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 6).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 7).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 8).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 9).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 10).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 11).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == 12).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoria";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaESubcategoria(string nomeCategoria, string nomeSubcategoria)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();

            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 1).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 2).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 3).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 4).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 5).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 6).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 7).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 8).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 9).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 10).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 11).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == 12).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria)
                .Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria)
                .Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaESubcategoria";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaEMes(string nomeCategoria, string nomeSubcategoria, int mes)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            switch (mes)
            {
                case 1:
                    meses.Janeiro =
                          contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                          && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                          contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                          && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria 
                && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria 
                && p.Data.Month == mes).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaSubcategoriaEMes";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaEAno(string nomeCategoria, string nomeSubcategoria, int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 1).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 2).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 3).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 4).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 5).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 6).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 7).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 8).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 9).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 10).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 11).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano && i.Data.Month == 12).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Year == ano).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaSubcategoriaEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaSubcategoriaMesEAno(string nomeCategoria, string nomeSubcategoria, int mes, int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            switch (mes)
            {
                case 1:
                    meses.Janeiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                        && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Data.Year == ano && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.NomeSubcategoria == nomeSubcategoria
                && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaSubcategoriaMesEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaMesEAno(string nomeCategoria, int mes, int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            switch (mes)
            {
                case 1:
                    meses.Janeiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaMesEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaEMes(string nomeCategoria, int mes)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            switch (mes)
            {
                case 1:
                    meses.Janeiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Month == mes).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Month == mes).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaEMes";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorCategoriaEAno(string nomeCategoria, int ano)
    {

        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 1).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 2).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 3).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 4).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 5).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 6).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 7).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 8).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 9).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 10).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 11).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano && i.Data.Month == 12).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TInvestimento.Where(i => i.NomeCategoria == nomeCategoria && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Data.Year == ano).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorCategoriaEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorMesEAno(int mes, int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            switch (mes)
            {
                case 1:
                    meses.Janeiro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                       contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                       contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                    contexto.TInvestimento.Where(i => i.Data.Month == mes && i.Data.Year == ano).Select(i => i.Valor).Sum() +
                    contexto.TPoupanca.Where(p => p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorMesEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarPorMes(int mes)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            switch (mes)
            {
                case 1:
                    meses.Janeiro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
            contexto.TInvestimento.Where(i => i.Data.Month == mes).Select(i => i.Valor).Sum() +
            contexto.TPoupanca.Where(p => p.Data.Month == mes).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorMes";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }        
    }
}

using AppFinanceiro.AcessarDados;
using AppFinanceiro.AcessarDados.Entidades;
using AppFinanceiro.GerenciarDados.Listas;
using System.Collections.ObjectModel;

namespace AppFinanceiro.GerenciarDados.Repositorios.Consultas;

public static class ConsultarDespesaRepositorio
{
    public static ObservableCollection<Despesa> ObterListaDeDespesas()
    {
        try
        {
            using (var contexto = new Contexto())
            {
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
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ObterListaDeDespesas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno ConsultarDespesasGeraisDeTodosOsAnos()
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();

            meses.Janeiro =
                contexto.TDespesa.Where(d => d.Data.Month == 1 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 1 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.Data.Month == 2 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 2 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.Data.Month == 3 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 3 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.Data.Month == 4 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 4 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.Data.Month == 5 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 5 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.Data.Month == 6 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 6 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.Data.Month == 7 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 7 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.Data.Month == 8 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 8 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.Data.Month == 9 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 9 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.Data.Month == 10 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 10 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.Data.Month == 11 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 11 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.Data.Month == 12 && d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 12 && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.Data.Year == DateTime.Now.Year).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Year == DateTime.Now.Year).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);
            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarDespesasGeraisDeTodosOsAnos";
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
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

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
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria)
                .Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa").Select(p => p.Valor).Sum();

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
                          contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                          && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                          contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                          && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;
                default:
                    break;
            }
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();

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
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
                          contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                          && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                          contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                          && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                        && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                        && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;
                default:
                    break;
            }
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.NomeSubcategoria == nomeSubcategoria
                && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.NomeSubcategoria == nomeSubcategoria
                && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano)
                        .Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Month == mes).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();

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
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 1).Select(p => p.Valor).Sum();
            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 2).Select(p => p.Valor).Sum();
            meses.Marco =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 3).Select(p => p.Valor).Sum();
            meses.Abril =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 4).Select(p => p.Valor).Sum();
            meses.Maio =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 5).Select(p => p.Valor).Sum();
            meses.Junho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 6).Select(p => p.Valor).Sum();
            meses.Julho =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 7).Select(p => p.Valor).Sum();
            meses.Agosto =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 8).Select(p => p.Valor).Sum();
            meses.Setembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 9).Select(p => p.Valor).Sum();
            meses.Outubro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 10).Select(p => p.Valor).Sum();
            meses.Novembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 11).Select(p => p.Valor).Sum();
            meses.Dezembro =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano && p.Data.Month == 12).Select(p => p.Valor).Sum();
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.NomeCategoria == nomeCategoria && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.NomeCategoria == nomeCategoria && p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
               contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
               contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                contexto.TDespesa.Where(d => d.Data.Month == mes && d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes && p.Data.Year == ano).Select(p => p.Valor).Sum();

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
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 2:
                    meses.Fevereiro =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 3:
                    meses.Marco =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 4:
                    meses.Abril =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 5:
                    meses.Maio =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 6:
                    meses.Junho =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 7:
                    meses.Julho =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 8:
                    meses.Agosto =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 9:
                    meses.Setembro =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 10:
                    meses.Outubro =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 11:
                    meses.Novembro =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                case 12:
                    meses.Dezembro =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();
                    break;

                default:
                    break;
            }
            meses.TotalAno =
                        contexto.TDespesa.Where(d => d.Data.Month == mes).Select(d => d.Valor).Sum() +
                        contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum();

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

    public static ListaDeValoresMesAno ConsultarPorAno(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();

            meses.Janeiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 1 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Fevereiro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 2 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Marco =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 3 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Abril =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 4 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Maio =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 5 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Junho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 6 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Julho =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 7 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Agosto =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 8 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Setembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 9 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Outubro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 10 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Novembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 11 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.Dezembro =
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Month == 12 && p.Data.Year == ano).Select(p => p.Valor).Sum();

            meses.TotalAno =
                contexto.TDespesa.Where(d => d.Data.Year == ano).Select(d => d.Valor).Sum() +
                contexto.TPoupanca.Where(p => p.Tipo == "Despesa" && p.Data.Year == ano).Select(p => p.Valor).Sum();

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "ConsultarPorEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}

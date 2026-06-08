using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioReceitasRepositorio
{
    private static readonly string[] rendaAposentadoriaEDecimoTerceiro = ["Aposentadoria", "Décimo Terceiro"];
    private static readonly string[] fluxoDeCaixaSaldoDaCarteiraRenda = ["Renda", "Renda de Investimentos"];
    private static readonly string[] rendaTotal = ["Renda", "Renda de Investimentos"];
    private static readonly string[] rendaCreditosPoupanca = ["Renda", "Créditos da Poupança"];
    private static readonly string[] saldoDaCarteiraRenda = ["Saldo da Carteira", "Renda"];

    public static ListaDeValoresMesAno RelatorioDeBenefíciosDoINSS(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 1).Select(r => r.Valor).Sum();
            meses.Fevereiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 2).Select(r => r.Valor).Sum();
            meses.Marco =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 3).Select(r => r.Valor).Sum();
            meses.Abril =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 4).Select(r => r.Valor).Sum();
            meses.Maio =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 5).Select(r => r.Valor).Sum();
            meses.Junho =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 6).Select(r => r.Valor).Sum();
            meses.Julho =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 7).Select(r => r.Valor).Sum();
            meses.Agosto =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 8).Select(r => r.Valor).Sum();
            meses.Setembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 9).Select(r => r.Valor).Sum();
            meses.Outubro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 10).Select(r => r.Valor).Sum();
            meses.Novembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 11).Select(r => r.Valor).Sum();
            meses.Dezembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == 12).Select(r => r.Valor).Sum();
            meses.TotalAno =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria)).Select(r => r.Valor).Sum();

            listaDeValoresMesAno.Add(meses);
            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeBenefíciosDoINSS";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDeTodasAsReceitas(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 1).Select(r => r.Valor).Sum();
            meses.Fevereiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 2).Select(r => r.Valor).Sum();
            meses.Marco =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 3).Select(r => r.Valor).Sum();
            meses.Abril =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 4).Select(r => r.Valor).Sum();
            meses.Maio =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 5).Select(r => r.Valor).Sum();
            meses.Junho =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 6).Select(r => r.Valor).Sum();
            meses.Julho =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 7).Select(r => r.Valor).Sum();
            meses.Agosto =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 8).Select(r => r.Valor).Sum();
            meses.Setembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 9).Select(r => r.Valor).Sum();
            meses.Outubro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 10).Select(r => r.Valor).Sum();
            meses.Novembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 11).Select(r => r.Valor).Sum();
            meses.Dezembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 12).Select(r => r.Valor).Sum();
            meses.TotalAno =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria)).Select(r => r.Valor).Sum();

            listaDeValoresMesAno.Add(meses);
            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeBenefíciosDoINSSJurosDaPoupancaEBonus";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDeDescontosNoBeneficioDoINSS(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 1).Select(r => r.Valor).Sum();
            meses.Fevereiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 2).Select(r => r.Valor).Sum();
            meses.Marco =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 3).Select(r => r.Valor).Sum();
            meses.Abril =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 4).Select(r => r.Valor).Sum();
            meses.Maio =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 5).Select(r => r.Valor).Sum();
            meses.Junho =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 6).Select(r => r.Valor).Sum();
            meses.Julho =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 7).Select(r => r.Valor).Sum();
            meses.Agosto =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 8).Select(r => r.Valor).Sum();
            meses.Setembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 9).Select(r => r.Valor).Sum();
            meses.Outubro =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 10).Select(r => r.Valor).Sum();
            meses.Novembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 11).Select(r => r.Valor).Sum();
            meses.Dezembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == 12).Select(r => r.Valor).Sum();
            meses.TotalAno =
                contexto.TReceita.Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS").Select(r => r.Valor).Sum();

            listaDeValoresMesAno.Add(meses);
            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDeDescontosNoBeneficioDoINSS";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDoFluxoDeCaixaReceitasMenosDespesas(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && fluxoDeCaixaSaldoDaCarteiraRenda.Contains(r.NomeCategoria) && r.Data.Month == 1).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 1).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum());
            meses.Fevereiro =
                contexto.TReceita.Where(r => r.Data.Year == ano && fluxoDeCaixaSaldoDaCarteiraRenda.Contains(r.NomeCategoria) && r.Data.Month == 2).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 2).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum());
            meses.Marco =
                 contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 3).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 3).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum());
            meses.Abril =
                 contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 4).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 4).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum());
            meses.Maio =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 5).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 5).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum());
            meses.Junho =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 6).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 6).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum());
            meses.Julho =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 7).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 7).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum());
            meses.Agosto =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 8).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 8).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum());
            meses.Setembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 9).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 9).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum());
            meses.Outubro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 10).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 10).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum());
            meses.Novembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 11).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 11).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum());
            meses.Dezembro =
                contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == 12).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == 12).Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum());
            meses.TotalAno =
                contexto.TReceita.Where(r => r.Data.Year == ano && fluxoDeCaixaSaldoDaCarteiraRenda.Contains(r.NomeCategoria)).Select(r => r.Valor).Sum() -
                (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum() +
                contexto.TDespesa.Where(d => d.Data.Year == ano && d.Tipo == "Despesa").Select(d => d.Valor).Sum());

            listaDeValoresMesAno.Add(meses);
            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDoFluxoDeCaixaReceitasMenosDespesas";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }

    public static ListaDeValoresMesAno RelatorioDoSaldoDaCarteiraPorMesEAno(int ano)
    {
        try
        {
            Meses meses = new();
            ListaDeValoresMesAno listaDeValoresMesAno = [];
            using var contexto = new Contexto();
            meses.Janeiro =
              (contexto.TReceita.Where(r => r.Data.Year == ano && saldoDaCarteiraRenda.Contains(r.NomeCategoria) && r.Data.Month == 1).Select(r => r.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 1).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 1).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 1).Select(r => r.Valor).Sum());

            meses.Fevereiro =
              (contexto.TReceita.Where(r => r.Data.Year == ano && saldoDaCarteiraRenda.Contains(r.NomeCategoria) && r.Data.Month == 2).Select(r => r.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 2).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 2).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 2).Select(r => r.Valor).Sum());
            meses.Fevereiro = meses.Janeiro + meses.Fevereiro;

            meses.Marco =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 3).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 3).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 3).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 3).Select(r => r.Valor).Sum());
            meses.Marco = meses.Fevereiro + meses.Marco;

            meses.Abril =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 4).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 4).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 4).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 4).Select(r => r.Valor).Sum());
            meses.Abril = meses.Marco + meses.Abril;

            meses.Maio =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 5).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 5).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 5).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 5).Select(r => r.Valor).Sum());
            meses.Maio = meses.Abril + meses.Maio;

            meses.Junho =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 6).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 6).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 6).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 6).Select(r => r.Valor).Sum());
            meses.Junho = meses.Maio + meses.Junho;

            meses.Julho =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 7).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 7).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 7).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 7).Select(r => r.Valor).Sum());
            meses.Julho = meses.Junho + meses.Julho;

            meses.Agosto =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 8).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 8).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 8).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 8).Select(r => r.Valor).Sum());
            meses.Agosto = meses.Julho + meses.Agosto;

            meses.Setembro =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 9).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 9).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 9).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 9).Select(r => r.Valor).Sum());
            meses.Setembro = meses.Agosto + meses.Setembro;

            meses.Outubro =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 10).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 10).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 10).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 10).Select(r => r.Valor).Sum());
            meses.Outubro = meses.Setembro + meses.Outubro;

            meses.Novembro =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 11).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 11).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 11).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 11).Select(r => r.Valor).Sum());
            meses.Novembro = meses.Outubro + meses.Novembro;

            meses.Dezembro =
              (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == 12).Select(p => p.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == 12).Select(p => p.Valor).Sum()) -

              (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == 12).Select(d => d.Valor).Sum() +
              contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == 12).Select(r => r.Valor).Sum());
            meses.Dezembro = meses.Novembro + meses.Dezembro;

            meses.SaldoCarteira = meses.Dezembro;

            listaDeValoresMesAno.Add(meses);

            return listaDeValoresMesAno;
        }
        catch (Exception ex)
        {
            Mensagens.NomeDoMetodo = "RelatorioDoSaldoDaCarteiraPorMesEAno";
            Mensagens.ErroDeExcecaoENomeDoMetodo(ex, Mensagens.NomeDoMetodo);
            return [];
        }
    }
}

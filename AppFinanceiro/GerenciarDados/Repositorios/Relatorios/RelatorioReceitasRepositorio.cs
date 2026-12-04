using AppFinanceiro.AcessarDados;
using AppFinanceiro.GerenciarDados.Listas;

namespace AppFinanceiro.GerenciarDados.Repositorios.Relatorios;

public static class RelatorioReceitasRepositorio
{
    private static readonly string[] rendaAposentadoriaEDecimoTerceiro = ["Aposentadoria", "Décimo Terceiro"];
    private static readonly string[] rendaTotal = ["Renda", "Renda de Investimentos"];
    private static readonly string[] rendaCreditosPoupanca = ["Renda", "Créditos da Poupança"];
    private static readonly string[] saldoDaCarteiraRenda = ["Saldo da Carteira", "Renda"];

    public static ListaDeValoresMesAno RelatorioDeBenefíciosDoINSS(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TReceita
                .Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria) && r.Data.Month == mes)
                .Select(r => r.Valor).Sum());

        meses.TotalAno =
            contexto.TReceita
                .Where(r => r.Data.Year == ano && rendaAposentadoriaEDecimoTerceiro.Contains(r.NomeSubcategoria))
                .Select(r => r.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDeTodasAsReceitas(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TReceita
                .Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == mes)
                .Select(r => r.Valor).Sum());

        meses.TotalAno =
            contexto.TReceita
                .Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria))
                .Select(r => r.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDeDescontosNoBeneficioDoINSS(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TReceita
                .Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS" && r.Data.Month == mes)
                .Select(r => r.Valor).Sum());

        meses.TotalAno =
            contexto.TReceita
                .Where(r => r.Data.Year == ano && r.NomeCategoria == "Descontos no Benefício do INSS")
                .Select(r => r.Valor).Sum();

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDoFluxoDeCaixaReceitasMenosDespesas(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        meses.Preencher(mes =>
            contexto.TReceita
                .Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria) && r.Data.Month == mes)
                .Select(r => r.Valor).Sum() -
            (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa" && p.Data.Month == mes).Select(p => p.Valor).Sum() +
             contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum()));

        meses.TotalAno =
            contexto.TReceita.Where(r => r.Data.Year == ano && rendaTotal.Contains(r.NomeCategoria)).Select(r => r.Valor).Sum() -
            (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.Tipo == "Despesa").Select(p => p.Valor).Sum() +
             contexto.TDespesa.Where(d => d.Data.Year == ano && d.Tipo == "Despesa").Select(d => d.Valor).Sum());

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }

    public static ListaDeValoresMesAno RelatorioDoSaldoDaCarteiraPorMesEAno(int ano)
    {
        Meses meses = new();
        ListaDeValoresMesAno listaDeValoresMesAno = [];
        using var contexto = new Contexto();

        // Janeiro e Fevereiro usam a receita "Saldo da Carteira/Renda";
        // de março em diante o saldo é atualizado pela poupança "Renda".
        decimal MovimentoPorReceita(int mes) =>
            (contexto.TReceita.Where(r => r.Data.Year == ano && saldoDaCarteiraRenda.Contains(r.NomeCategoria) && r.Data.Month == mes).Select(r => r.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == mes).Select(p => p.Valor).Sum()) -
            (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == mes).Select(p => p.Valor).Sum());

        decimal MovimentoPorPoupanca(int mes) =>
            (contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeCategoria == "Renda" && p.Data.Month == mes).Select(p => p.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && p.NomeSubcategoria == "Saque" && p.Data.Month == mes).Select(p => p.Valor).Sum()) -
            (contexto.TDespesa.Where(d => d.Data.Year == ano && d.Data.Month == mes).Select(d => d.Valor).Sum() +
             contexto.TPoupanca.Where(p => p.Data.Year == ano && rendaCreditosPoupanca.Contains(p.NomeCategoria) && p.Data.Month == mes).Select(p => p.Valor).Sum());

        decimal saldoAcumulado = 0m;
        meses.Preencher(mes =>
        {
            saldoAcumulado += mes <= 2 ? MovimentoPorReceita(mes) : MovimentoPorPoupanca(mes);
            return saldoAcumulado;
        });

        meses.SaldoCarteira = meses.Dezembro;

        listaDeValoresMesAno.Add(meses);
        return listaDeValoresMesAno;
    }
}

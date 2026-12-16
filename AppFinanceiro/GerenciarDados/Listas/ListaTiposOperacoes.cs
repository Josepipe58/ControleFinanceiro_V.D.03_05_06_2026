namespace AppFinanceiro.GerenciarDados.Listas;

public static class ListaTiposOperacoes
{
    public static List<string> ListaOperacoesPoupanca()
    {
        var listaDetipos = new List<string>()
        {
            "Crédito",
            "Despesa",
            "Débito",
            "Renda",               
            "Saldo Anterior"

        };
        return listaDetipos;
    }

    public static List<string> ListaOperacoesInvestimento()
    {
        var listaDetipos = new List<string>()
        {
           "Crédito",
           "Débito",
           "Saldo Anterior",
           "Saldo Inicial"
        };
        return listaDetipos;
    }

    public static List<string> ListaOperacoesDeReceita()
    {
        var listaDetipos = new List<string>()
        {
            "Crédito",
            "Renda",
            "Carteira",
            "Saldo Anterior"
        };
        return listaDetipos;
    }
}

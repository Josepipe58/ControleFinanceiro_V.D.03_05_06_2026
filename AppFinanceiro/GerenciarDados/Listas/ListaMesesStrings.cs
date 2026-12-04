namespace AppFinanceiro.GerenciarDados.Listas;

public class ListaMesesStrings
{
    public static List<string> ObterListaDeMeses()
    {
        var culture = Moeda.CulturaBrasil;
        var meses = new List<string>();
        for (int i = 1; i <= 12; i++)
        {
            var nome = culture.DateTimeFormat.GetMonthName(i);
            if (!string.IsNullOrWhiteSpace(nome))
                meses.Add(nome);
        }
        return meses;
    }
}

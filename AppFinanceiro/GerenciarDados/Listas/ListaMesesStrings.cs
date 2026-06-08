using System.Globalization;

namespace AppFinanceiro.GerenciarDados.Listas;

public class ListaMesesStrings
{
    public static List<string> ObterListaDeMeses()
    {
        DateTime mes = DateTime.Now;
        CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
        TextInfo textInfo = cultureInfo.TextInfo;
        string mesAtual = textInfo.ToTitleCase(mes.Month.ToString());
        mesAtual = (mesAtual == "Agosto") ? "Agôsto" : mesAtual;
        var listaDeMeses = new List<string>()
        {
            //mesAtual,
            "Janeiro",
            "Fevereiro",
            "Março",
            "Abril",
            "Maio",
            "Junho",
            "Julho",
            "Agôsto",
            "Setembro",
            "Outubro",
            "Novembro",
            "Dezembro",
        };
        return listaDeMeses;
    }
}

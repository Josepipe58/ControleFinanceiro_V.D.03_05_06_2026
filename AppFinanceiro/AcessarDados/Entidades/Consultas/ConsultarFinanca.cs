namespace AppFinanceiro.AcessarDados.Entidades.Consultas;
public class ConsultarFinanca
{
    public string NomeCategoria { get; set; } = string.Empty;
    public string NomeSubcategoria { get; set; } = string.Empty;
    public string Mes { get; set; } = string.Empty;
    public string LblTitulo { get; set; } = string.Empty;
    public int IndiceMes { get; set; }
    public List<string> ListaDeMeses { get; set; }

    public ConsultarFinanca()
    {
        ListaDeMeses = [];
    }
    public ConsultarFinanca(List<string> listaDeMeses)
    {
        ListaDeMeses = listaDeMeses;
    }
}

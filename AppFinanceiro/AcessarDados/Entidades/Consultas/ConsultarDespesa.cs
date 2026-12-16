namespace AppFinanceiro.AcessarDados.Entidades.Consultas;
public class ConsultarDespesa
{
    public int Id { get; set; }
    public string NomeCategoria { get; set; } = string.Empty;
    public string NomeSubcategoria { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public string Mes { get; set; } = string.Empty;
    public string LblTitulo { get; set; } = string.Empty;
    public int IndiceMes { get; set; }
    public int PesquisarAno { get; set; }
}

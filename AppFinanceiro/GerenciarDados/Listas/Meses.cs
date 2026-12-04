namespace AppFinanceiro.GerenciarDados.Listas;

public class Meses
{
    public decimal Janeiro { get; set; }
    public decimal Fevereiro { get; set; }
    public decimal Marco { get; set; }
    public decimal Abril { get; set; }
    public decimal Maio { get; set; }
    public decimal Junho { get; set; }
    public decimal Julho { get; set; }
    public decimal Agosto { get; set; }
    public decimal Setembro { get; set; }
    public decimal Outubro { get; set; }
    public decimal Novembro { get; set; }
    public decimal Dezembro { get; set; }
    public decimal TotalAno { get; set; }
    public decimal SaldoCarteira { get; set; }

    /// <summary>
    /// Acesso aos meses por número (1 = Janeiro ... 12 = Dezembro).
    /// Números fora desse intervalo são ignorados.
    /// </summary>
    public decimal this[int mes]
    {
        get => mes switch
        {
            1 => Janeiro,
            2 => Fevereiro,
            3 => Marco,
            4 => Abril,
            5 => Maio,
            6 => Junho,
            7 => Julho,
            8 => Agosto,
            9 => Setembro,
            10 => Outubro,
            11 => Novembro,
            12 => Dezembro,
            _ => 0m,
        };
        set
        {
            switch (mes)
            {
                case 1: Janeiro = value; break;
                case 2: Fevereiro = value; break;
                case 3: Marco = value; break;
                case 4: Abril = value; break;
                case 5: Maio = value; break;
                case 6: Junho = value; break;
                case 7: Julho = value; break;
                case 8: Agosto = value; break;
                case 9: Setembro = value; break;
                case 10: Outubro = value; break;
                case 11: Novembro = value; break;
                case 12: Dezembro = value; break;
                default: break;
            }
        }
    }

    /// <summary>
    /// Preenche os doze meses com o resultado da função informada,
    /// evitando doze atribuições repetidas em cada consulta.
    /// </summary>
    public void Preencher(Func<int, decimal> calcularValorDoMes)
    {
        for (int mes = 1; mes <= 12; mes++)
            this[mes] = calcularValorDoMes(mes);
    }
}

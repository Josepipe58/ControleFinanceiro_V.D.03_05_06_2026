using System.Globalization;
using System.Text;

namespace AppFinanceiro.GerenciarDados;

/// <summary>
/// Conversão e formatação de valores monetários independentes da cultura do Windows.
/// Aceita entradas como "R$ 1.234,56", "1234,56", "1234.56" e "1,234.56".
/// </summary>
public static class Moeda
{
    public static readonly CultureInfo CulturaBrasil = CultureInfo.GetCultureInfo("pt-BR");

    public static string Formatar(decimal valor) => valor.ToString("C2", CulturaBrasil);

    public static string FormatarPercentual(decimal percentual) =>
        percentual.ToString("N2", CulturaBrasil) + " %";

    public static bool TryParse(string texto, out decimal valor) =>
        TentarConverter(texto, out valor);

    public static bool TryParsePercentual(string texto, out decimal valor) =>
        TentarConverter(texto, out valor);

    /// <summary>
    /// Converte um texto monetário. Texto nulo vira 0; texto inválido gera
    /// <see cref="FormatException"/> com uma mensagem clara.
    /// </summary>
    public static decimal Parsear(string texto)
    {
        if (texto is null)
            return 0m;

        if (TentarConverter(texto, out decimal valor))
            return valor;

        throw new FormatException($"Valor monetário inválido: \"{texto}\".");
    }

    /// <summary>
    /// Converte um percentual ("12,5" ou "12,5%"). Texto nulo vira 0;
    /// texto inválido gera <see cref="FormatException"/>.
    /// </summary>
    public static decimal ParsearPercentual(string texto)
    {
        if (texto is null)
            return 0m;

        if (TentarConverter(texto, out decimal valor))
            return valor;

        throw new FormatException($"Percentual inválido: \"{texto}\".");
    }

    private static bool TentarConverter(string texto, out decimal valor)
    {
        valor = 0m;

        if (string.IsNullOrWhiteSpace(texto))
            return false;

        bool negativo = texto.Contains('-');

        // Mantém apenas dígitos e separadores; remove "R$", "%", espaços etc.
        var digitos = new StringBuilder(texto.Length);
        foreach (char c in texto)
        {
            if (char.IsDigit(c) || c == '.' || c == ',')
                digitos.Append(c);
        }

        if (digitos.Length == 0)
            return false;

        string numero = digitos.ToString();

        int ultimaVirgula = numero.LastIndexOf(',');
        int ultimoPonto = numero.LastIndexOf('.');

        if (ultimaVirgula >= 0 && ultimoPonto >= 0)
        {
            // O separador mais à direita é o decimal; o outro é de milhar.
            char separadorDecimal = ultimaVirgula > ultimoPonto ? ',' : '.';
            char separadorMilhar = separadorDecimal == ',' ? '.' : ',';
            numero = numero.Replace(separadorMilhar.ToString(), string.Empty)
                           .Replace(separadorDecimal, '.');
        }
        else if (ultimaVirgula >= 0)
        {
            // Apenas vírgulas: a última é decimal (padrão pt-BR).
            string parteInteira = numero[..ultimaVirgula].Replace(",", string.Empty);
            string parteDecimal = numero[(ultimaVirgula + 1)..];
            numero = parteInteira + "." + parteDecimal;
        }
        else if (ultimoPonto >= 0)
        {
            string[] partes = numero.Split('.');

            if (partes.Length > 2)
            {
                // "1.234.567" -> separadores de milhar.
                numero = string.Join(string.Empty, partes);
            }
            else if (partes[1].Length == 3 && partes[0].Length is > 0 and <= 3)
            {
                // "1.234" -> milhar no padrão pt-BR.
                numero = partes[0] + partes[1];
            }
        }

        numero = numero.TrimEnd('.');

        if (!decimal.TryParse(numero,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out valor))
        {
            return false;
        }

        if (negativo)
            valor = -Math.Abs(valor);

        return true;
    }
}

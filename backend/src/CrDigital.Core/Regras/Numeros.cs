using System.Globalization;

namespace CrDigital.Core.Regras;

public static class Numeros
{
    /// <summary>Lê um número gravado como texto. Vírgula e ponto são separadores decimais; não há milhar.</summary>
    public static bool TentarConverter(string? texto, out double valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;
        if (!double.TryParse(texto.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var lido)
            || !double.IsFinite(lido)) return false;
        valor = lido;
        return true;
    }
}

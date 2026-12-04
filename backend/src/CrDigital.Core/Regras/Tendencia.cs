using System.Text.Json;

namespace CrDigital.Core.Regras;

public static class Tendencia
{
    private const string Estavel = "ESTAVEL";
    private const double Margem = 0.5;

    public static string Calcular(string? kpiJson, double oee, double? oeeAnterior)
    {
        if (string.IsNullOrWhiteSpace(kpiJson)) return Estavel;
        try
        {
            using var documento = JsonDocument.Parse(kpiJson);
            var raiz = documento.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object) return Estavel;
            if (!raiz.TryGetProperty("tendencia", out var campo) && !raiz.TryGetProperty("trend", out campo))
                return Estavel;
            var texto = campo.GetString();
            return string.IsNullOrWhiteSpace(texto) ? Estavel : texto;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            return Comparar(oee, oeeAnterior);
        }
    }

    private static string Comparar(double oee, double? anterior)
    {
        if (anterior is not { } base_) return Estavel;
        if (oee > base_ + Margem) return "MELHORA";
        return oee < base_ - Margem ? "QUEDA" : Estavel;
    }
}

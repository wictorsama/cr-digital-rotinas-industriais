namespace CrDigital.Core.Regras;

public static class Indicadores
{
    public static (double? Override, double Efetivo) ValorEfetivo(double real, string? overrideTexto) =>
        Numeros.TentarConverter(overrideTexto, out var valor) ? (valor, valor) : (null, real);
}

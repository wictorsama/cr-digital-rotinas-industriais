namespace CrDigital.Core.Regras;

public static class Metas
{
    public static double Resolver(string? valorMeta, double metaPadrao) =>
        Numeros.TentarConverter(valorMeta, out var valor) ? valor : metaPadrao;
}

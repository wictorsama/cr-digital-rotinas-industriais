namespace CrDigital.Core.Regras;

public static class TempoReuniao
{
    private const int ToleranciaSegundos = 300;

    public static string Classificar(string nivel, int segundos)
    {
        if (segundos <= 0) return "NO_PRAZO";
        var esperado = SegundosEsperados(nivel);
        if (segundos > esperado + ToleranciaSegundos) return "ESTOURO_CRITICO";
        if (segundos > esperado) return "ACIMA_DO_PREVISTO";
        return segundos < esperado / 3 ? "MUITO_CURTA" : "NO_PRAZO";
    }

    private static int SegundosEsperados(string nivel) => Niveis.Ordem(nivel) switch
    {
        1 => 600,
        2 => 900,
        3 => 1200,
        4 => 1800,
        5 => 2400,
        _ => 900
    };
}

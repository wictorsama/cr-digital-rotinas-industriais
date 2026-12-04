namespace CrDigital.Core.Regras;

public static class PrioridadePiap
{
    private static readonly string[] ImpactoGrave = ["PARADA", "SEGURAN", "CRITIC"];
    private static readonly string[] ImpactoModerado = ["VELOCIDADE", "PERDA", "QUALIDADE"];

    public static string Calcular(bool top3, bool goAndSee, bool suporte, string? status,
        int totalEscalonamentos, int maiorNivel, string? impacto)
    {
        var pontos = (top3 ? 35 : 0) + (goAndSee ? 20 : 0) + (suporte ? 25 : 0);
        pontos += totalEscalonamentos switch { >= 3 => 30, 2 => 20, 1 => 10, _ => 0 };
        pontos += maiorNivel switch { >= 4 => 25, 3 => 15, _ => 0 };
        pontos += PontosDoImpacto(impacto);
        if (status?.Trim().ToUpperInvariant() is "FECHADO" or "CONCLUIDO" or "RESOLVIDO") pontos /= 4;

        return pontos switch
        {
            >= 80 => "P0_IMEDIATA",
            >= 55 => "P1_ALTA",
            >= 30 => "P2_MEDIA",
            _ => "P3_ROTINA"
        };
    }

    private static int PontosDoImpacto(string? impacto)
    {
        if (string.IsNullOrWhiteSpace(impacto)) return 0;
        var texto = impacto.ToUpperInvariant();
        if (ImpactoGrave.Any(texto.Contains)) return 25;
        return ImpactoModerado.Any(texto.Contains) ? 10 : 0;
    }
}

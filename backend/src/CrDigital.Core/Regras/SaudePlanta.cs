namespace CrDigital.Core.Regras;

public static class SaudePlanta
{
    public static string Avaliar(double oee, double delay, double speedLoss, double waste,
        int vermelhos, int amarelos, int overrides)
    {
        var risco = oee switch { < 75 => 40, < 85 => 20, < 90 => 5, _ => 0 };
        risco += delay switch { > 8 => 20, > 5 => 10, _ => 0 };
        risco += speedLoss switch { > 6 => 15, > 3.5 => 7, _ => 0 };
        risco += waste switch { > 4 => 15, > 2 => 8, _ => 0 };
        risco += vermelhos switch { >= 4 => 25, >= 2 => 12, _ => 0 };
        if (amarelos >= 6) risco += 10;
        if (overrides >= 3) risco += 10;

        return risco switch
        {
            >= 60 => "CRITICO_ESCALONAR_N4",
            >= 35 => "ATENCAO_REVISAR_N3",
            >= 15 => "OBSERVACAO_N2",
            _ => "ESTAVEL_N1"
        };
    }
}

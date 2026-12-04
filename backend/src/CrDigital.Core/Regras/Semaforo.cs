namespace CrDigital.Core.Regras;

public static class Semaforo
{
    public const string Verde = "VERDE";
    public const string Amarelo = "AMARELO";
    public const string Vermelho = "VERMELHO";

    /// <summary>No OEE o valor maior é melhor; nos demais indicadores, o menor.</summary>
    public static string Calcular(string nomeIndicador, double valor, double limiteVerde, double limiteAmarelo)
    {
        var maiorMelhor = nomeIndicador == "OEE";
        if (maiorMelhor ? valor >= limiteVerde : valor <= limiteVerde) return Verde;
        if (maiorMelhor ? valor >= limiteAmarelo : valor <= limiteAmarelo) return Amarelo;
        return Vermelho;
    }
}

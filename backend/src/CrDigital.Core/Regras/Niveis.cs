namespace CrDigital.Core.Regras;

public static class Niveis
{
    /// <summary>Posição de N1 a N5 na hierarquia; 0 quando o texto não é um nível.</summary>
    public static int Ordem(string? nivel) => nivel?.Trim().ToUpperInvariant() switch
    {
        "N1" => 1,
        "N2" => 2,
        "N3" => 3,
        "N4" => 4,
        "N5" => 5,
        _ => 0
    };

    public static string ClassificarSalto(string origem, string destino)
    {
        var de = Ordem(origem);
        var para = Ordem(destino);
        if (de == 0 || para == 0) return "INDEFINIDO";
        return (para - de) switch
        {
            < 0 => "DEVOLUCAO_NIVEL_INFERIOR",
            0 => "REABERTURA_MESMO_NIVEL",
            1 => "ESCALONAMENTO_DIRETO",
            2 => "ESCALONAMENTO_ACELERADO",
            _ => "ESCALONAMENTO_EMERGENCIAL"
        };
    }
}

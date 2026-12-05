namespace CrDigital.Core.Dados;

public class EscalonamentoLinha : EscalonamentoDados
{
    public string? PiapProblema { get; init; }
    public string? PiapStatus { get; init; }
    public int? PiapPlantaId { get; init; }
}

/// <summary>Um elo anterior de um escalonamento; <c>Profundidade</c> 1 é o anterior imediato.</summary>
public class EloLinha
{
    public long Raiz { get; init; }
    public long Id { get; init; }
    public string NivelOrigem { get; init; } = "";
    public string NivelDestino { get; init; } = "";
    public int Profundidade { get; init; }
}

public record EscalonamentosDados(IReadOnlyList<EscalonamentoLinha> Itens, IReadOnlyList<EloLinha> Elos);

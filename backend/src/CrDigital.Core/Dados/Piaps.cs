namespace CrDigital.Core.Dados;

public class PiapDados
{
    public long Id { get; init; }
    public int? CriadoPor { get; init; }
    public string Problema { get; init; } = "";
    public string Impacto { get; init; } = "";
    public string AcaoImediata { get; init; } = "";
    public bool Top3 { get; init; }
    public bool GoAndSee { get; init; }
    public bool SuporteSolicitado { get; init; }
    public string Status { get; init; } = "";
    public string CriadoEm { get; init; } = "";
}

public class PiapLinha : PiapDados
{
    public int PlantaId { get; init; }
    public long ReuniaoId { get; init; }
    public string? AutorNome { get; init; }
    public string? AutorCargo { get; init; }
}

public class EscalonamentoDados
{
    public long Id { get; init; }
    public long PiapId { get; init; }
    public string NivelOrigem { get; init; } = "";
    public string NivelDestino { get; init; } = "";
    public long? CampoEscalonadoId { get; init; }
    public string Motivo { get; init; } = "";
    public string CriadoEm { get; init; } = "";
}

public class ComentarioLinha
{
    public long Id { get; init; }
    public long EntidadeId { get; init; }
    public string? Autor { get; init; }
    public string Texto { get; init; } = "";
    public string CriadoEm { get; init; } = "";
}

public record PiapsDados(
    IReadOnlyList<PiapLinha> Piaps,
    IReadOnlyList<EscalonamentoDados> Escalonamentos,
    IReadOnlyList<ComentarioLinha> Comentarios);

namespace CrDigital.Core.Contratos;

public record FiltroEscalonamentos(string? NivelOrigem, string? NivelDestino);

public record Elo(long Id, string NivelOrigem, string NivelDestino);

public record PiapResumo(string? Problema, string? Status, int PlantaId);

public record EscalonamentoItem(
    long Id, long PiapId, string NivelOrigem, string NivelDestino, long? CampoEscalonadoId, Elo? EscalonamentoAnterior,
    string Motivo, string CriadoEm, PiapResumo? PiapResumo, IReadOnlyList<Elo> CadeiaAnterior, string TipoMovimento);

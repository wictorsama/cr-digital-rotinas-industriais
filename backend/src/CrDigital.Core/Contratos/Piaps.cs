namespace CrDigital.Core.Contratos;

public record FiltroPiaps(string? Status, bool? Top3);

public record PessoaResumo(int Id, string? Nome, string? Cargo);

public record EscalonamentoDoPiap(
    long Id, string NivelOrigem, string NivelDestino, long? CampoEscalonadoId, string Motivo, string CriadoEm);

public record ComentarioItem(long Id, string Autor, string Texto, string CriadoEm);

public record PiapItem(
    long Id, int PlantaId, long ReuniaoId, PessoaResumo? CriadoPor, string Problema, string Impacto,
    string AcaoImediata, bool Top3, bool GoAndSee, bool SuporteSolicitado, string Status, string CriadoEm,
    IReadOnlyList<EscalonamentoDoPiap> Escalonamentos, IReadOnlyList<ComentarioItem> Comentarios, string Prioridade);

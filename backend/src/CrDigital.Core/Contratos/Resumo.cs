namespace CrDigital.Core.Contratos;

public record PlantaDaReuniao(string Nome, string? Codigo);

public record ReuniaoDetalhe(
    long Id, int PlantaId, PlantaDaReuniao? Planta, string Nivel, string DataReuniao, string DiaSemana,
    string Inicio, string Fim, string Status, int CampoTimerSegundos, string ResumoTexto);

public record Participante(int PessoaId, string Nome, string? Email, string? Cargo, bool Presente, string Papel);

public record PilarItem(int PilarId, string Descricao, int Ordem, int TimerSegundos, string Observacao);

public record IndicadorDaReuniao(
    long Id, int IndicadorId, string Nome, string Unidade, string Periodo, double Real, double Acumulado,
    double? OverrideValor, double ValorEfetivo, string Origem, string Semaforo, double Meta);

public record ComentarioDoPlano(string Texto, string CriadoEm);

public record PlanoItem(
    long Id, PessoaResumo? Dono, string Descricao, string Prazo, string Status, string Semaforo, bool Concluido,
    IReadOnlyList<ComentarioDoPlano> Comentarios);

public record EscalonamentoNoResumo(long Id, string NivelOrigem, string NivelDestino, long? CampoEscalonadoId, string Motivo);

public record PiapDaReuniao(
    long Id, int? CriadoPorId, PessoaResumo? CriadoPor, string Problema, string Impacto, string AcaoImediata, bool Top3, bool GoAndSee,
    bool SuporteSolicitado, string Status, string CriadoEm, IReadOnlyList<EscalonamentoNoResumo> Escalonamentos);

public record ResumoResposta(
    long TempoMs, int ConsultasSql, ReuniaoDetalhe Reuniao, int TempoTotalPilaresSegundos,
    IReadOnlyList<Participante> Participantes, IReadOnlyList<PilarItem> Pilares,
    IReadOnlyList<IndicadorDaReuniao> Indicadores, IReadOnlyList<PlanoItem> PlanosAcao,
    IReadOnlyList<PiapDaReuniao> Piaps, IReadOnlyList<ComentarioItem> Comentarios);

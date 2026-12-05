namespace CrDigital.Core.Contratos;

public record FiltroReunioes(int? PlantaId, string? Nivel, string? Turno);

public record ReuniaoItem(
    long Id, int PlantaId, string PlantaNome, string Nivel, string DataReuniao, string DiaSemana,
    string Inicio, string Fim, string Status, int CampoTimerSegundos, string ResumoTexto,
    int TotalParticipantes, int TotalPresentes, int TotalPiaps, int TotalPlanosAbertos, string StatusTempo);

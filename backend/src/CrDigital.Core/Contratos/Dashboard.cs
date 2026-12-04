namespace CrDigital.Core.Contratos;

public record PlantaResumo(int Id, string Nome, string Codigo);

public record KpiItem(
    long MedicaoId, int IndicadorId, string Nome, string Unidade, double Real, double Acumulado,
    double? OverrideValor, double ValorEfetivo, double Meta, string TipoPeriodo, string Origem, string Semaforo);

public record SnapshotItem(
    long Id, int PlantaId, string Periodo, double Delay, double SpeedLoss, double Waste, double Oee,
    string Tendencia, bool Recalculado, int TotalMedicoes, IReadOnlyList<KpiItem> Kpis);

public record DashboardResposta(
    PlantaResumo Planta, long TempoMs, int ConsultasSql, string? SaudeOperacional, IReadOnlyList<SnapshotItem> Snapshots);

namespace CrDigital.Core.Dados;

public class SnapshotLinha
{
    public long Id { get; init; }
    public int PlantaId { get; init; }
    public string Periodo { get; init; } = "";
    public double Delay { get; init; }
    public double SpeedLoss { get; init; }
    public double Waste { get; init; }
    public double Oee { get; init; }
    public string? KpiJson { get; init; }
    public bool Recalculado { get; init; }
}

public class IndicadorLinha
{
    public int Id { get; init; }
    public string Nome { get; init; } = "";
    public string Unidade { get; init; } = "%";
    public double Meta { get; init; }
    public double LimiteVerde { get; init; }
    public double LimiteAmarelo { get; init; }
}

/// <summary>Medição mais recente de um indicador em um período, com o total de medições do período.</summary>
public class MedicaoPeriodoLinha
{
    public long MedicaoId { get; init; }
    public int IndicadorId { get; init; }
    public string Periodo { get; init; } = "";
    public double Real { get; init; }
    public double Acumulado { get; init; }
    public string? OverrideValor { get; init; }
    public string Origem { get; init; } = "SISTEMA";
    public int TotalNoPeriodo { get; init; }
}

public class MetaLinha
{
    public int IndicadorId { get; init; }
    public string Periodo { get; init; } = "";
    public string? Valor { get; init; }
    public string? TipoPeriodo { get; init; }
}

public record DashboardDados(
    Planta Planta,
    IReadOnlyList<SnapshotLinha> Snapshots,
    IReadOnlyList<IndicadorLinha> Indicadores,
    IReadOnlyList<MedicaoPeriodoLinha> Medicoes,
    IReadOnlyList<MetaLinha> Metas);

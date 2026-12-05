using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Regras;

namespace CrDigital.Core.Montagem;

public static class MontagemDashboard
{
    public static DashboardResposta Montar(DashboardDados dados, long tempoMs, int consultas)
    {
        var indicadores = dados.Indicadores.ToDictionary(i => i.Id);
        var metas = dados.Metas.ToDictionary(m => (m.Periodo, m.IndicadorId));
        var medicoes = dados.Medicoes.ToLookup(m => m.Periodo);

        var snapshots = new List<SnapshotItem>(dados.Snapshots.Count);
        double? oeeAnterior = null;
        foreach (var s in dados.Snapshots)
        {
            var doPeriodo = medicoes[s.Periodo].OrderBy(m => m.IndicadorId).ToList();
            var kpis = doPeriodo
                .Select(m => Kpi(m, indicadores.GetValueOrDefault(m.IndicadorId), metas.GetValueOrDefault((m.Periodo, m.IndicadorId))))
                .ToList();

            snapshots.Add(new SnapshotItem(
                s.Id, s.PlantaId, s.Periodo, s.Delay, s.SpeedLoss, s.Waste, s.Oee,
                Tendencia.Calcular(s.KpiJson, s.Oee, oeeAnterior), s.Recalculado,
                doPeriodo.Count == 0 ? 0 : doPeriodo[0].TotalNoPeriodo, kpis));
            oeeAnterior = s.Oee;
        }

        var planta = new PlantaResumo(dados.Planta.Id, dados.Planta.Nome, dados.Planta.Codigo);
        return new(planta, tempoMs, consultas, Saude(snapshots), snapshots);
    }

    private static KpiItem Kpi(MedicaoPeriodoLinha m, IndicadorLinha? definicao, MetaLinha? meta)
    {
        var (substituto, efetivo) = Indicadores.ValorEfetivo(m.Real, m.OverrideValor);
        return new KpiItem(
            m.MedicaoId, m.IndicadorId, definicao?.Nome ?? "Desconhecido", definicao?.Unidade ?? "%",
            m.Real, m.Acumulado, substituto, efetivo,
            Metas.Resolver(meta?.Valor, definicao?.Meta ?? 0),
            string.IsNullOrWhiteSpace(meta?.TipoPeriodo) ? "DIA" : meta.TipoPeriodo,
            m.Origem,
            definicao is null
                ? Semaforo.Verde
                : Semaforo.Calcular(definicao.Nome, efetivo, definicao.LimiteVerde, definicao.LimiteAmarelo));
    }

    private static string? Saude(IReadOnlyList<SnapshotItem> snapshots)
    {
        if (snapshots.Count == 0) return null;
        double Media(Func<SnapshotItem, double> campo) => Math.Round(snapshots.Average(campo), 2);
        var kpis = snapshots.SelectMany(s => s.Kpis).ToList();

        return SaudePlanta.Avaliar(
            Media(s => s.Oee), Media(s => s.Delay), Media(s => s.SpeedLoss), Media(s => s.Waste),
            kpis.Count(k => k.Semaforo == Semaforo.Vermelho),
            kpis.Count(k => k.Semaforo == Semaforo.Amarelo),
            kpis.Count(k => k.OverrideValor is not null));
    }
}

using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Regras;

namespace CrDigital.Core.Montagem;

public static class MontagemReunioes
{
    public static ReuniaoItem Item(ReuniaoLinha r) => new(
        r.Id, r.PlantaId,
        r.PlantaNome is null ? $"Unidade #{r.PlantaId}" : $"{r.PlantaNome} ({r.PlantaCodigo ?? "N/A"})",
        r.Nivel, r.DataReuniao, r.DiaSemana, r.Inicio, r.Fim, r.Status, r.CampoTimerSegundos, r.ResumoTexto,
        r.TotalParticipantes, r.TotalPresentes, r.TotalPiaps, r.TotalPlanosAbertos,
        TempoReuniao.Classificar(r.Nivel, r.CampoTimerSegundos));
}

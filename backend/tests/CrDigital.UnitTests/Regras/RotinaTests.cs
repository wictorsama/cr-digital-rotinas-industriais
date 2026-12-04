using CrDigital.Core.Regras;

namespace CrDigital.UnitTests.Regras;

public class RotinaTests
{
    [Theory]
    [InlineData(false, "EM_ANDAMENTO", true)]
    [InlineData(false, null, true)]
    [InlineData(false, "cancelado", false)]
    [InlineData(false, "CONCLUIDO", false)]
    [InlineData(true, "NAO_INICIADO", false)]
    public void Plano_em_aberto(bool concluido, string? status, bool esperado) =>
        Assert.Equal(esperado, PlanoAcao.EstaAberto(concluido, status));

    [Theory]
    [InlineData("N1", 0, "NO_PRAZO")]
    [InlineData("N1", 199, "MUITO_CURTA")]
    [InlineData("N1", 200, "NO_PRAZO")]
    [InlineData("N1", 600, "NO_PRAZO")]
    [InlineData("N1", 601, "ACIMA_DO_PREVISTO")]
    [InlineData("N1", 900, "ACIMA_DO_PREVISTO")]
    [InlineData("N1", 901, "ESTOURO_CRITICO")]
    [InlineData("N2", 901, "ACIMA_DO_PREVISTO")]
    [InlineData("N3", 1201, "ACIMA_DO_PREVISTO")]
    [InlineData("N4", 1801, "ACIMA_DO_PREVISTO")]
    [InlineData("N5", 2401, "ACIMA_DO_PREVISTO")]
    [InlineData("??", 901, "ACIMA_DO_PREVISTO")]
    public void Tempo_da_reuniao(string nivel, int segundos, string esperado) =>
        Assert.Equal(esperado, TempoReuniao.Classificar(nivel, segundos));

    [Theory]
    [InlineData(true, true, true, "ABERTO", 0, 1, null, "P0_IMEDIATA")]
    [InlineData(true, true, true, "CONCLUIDO", 0, 1, null, "P3_ROTINA")]
    [InlineData(true, true, false, "ABERTO", 0, 1, null, "P1_ALTA")]
    [InlineData(true, false, false, "ABERTO", 0, 1, null, "P2_MEDIA")]
    [InlineData(false, false, false, "ABERTO", 0, 1, "parada", "P3_ROTINA")]
    [InlineData(false, false, false, "ABERTO", 1, 3, "parada", "P2_MEDIA")]
    [InlineData(false, false, true, "ABERTO", 2, 4, "perda", "P0_IMEDIATA")]
    [InlineData(false, false, true, "ABERTO", 3, 1, null, "P1_ALTA")]
    public void Prioridade_do_piap(bool top3, bool goAndSee, bool suporte, string status,
        int escalonamentos, int maiorNivel, string? impacto, string esperado) =>
        Assert.Equal(esperado, PrioridadePiap.Calcular(top3, goAndSee, suporte, status, escalonamentos, maiorNivel, impacto));

    [Theory]
    [InlineData(90, 5, 3.5, 2, 0, 0, 0, "ESTAVEL_N1")]
    [InlineData(84, 5, 3.5, 2, 0, 0, 0, "OBSERVACAO_N2")]
    [InlineData(74, 5, 3.5, 2, 0, 0, 0, "ATENCAO_REVISAR_N3")]
    [InlineData(74, 8.1, 3.5, 2, 0, 0, 0, "CRITICO_ESCALONAR_N4")]
    [InlineData(89, 6, 4, 3, 0, 0, 0, "OBSERVACAO_N2")]
    [InlineData(90, 5, 6.1, 4.1, 2, 6, 3, "CRITICO_ESCALONAR_N4")]
    [InlineData(90, 5, 3.5, 2, 4, 0, 0, "OBSERVACAO_N2")]
    public void Saude_da_planta(double oee, double delay, double speed, double waste,
        int vermelhos, int amarelos, int overrides, string esperado) =>
        Assert.Equal(esperado, SaudePlanta.Avaliar(oee, delay, speed, waste, vermelhos, amarelos, overrides));

    [Theory]
    [InlineData("N1", "N2", "ESCALONAMENTO_DIRETO")]
    [InlineData("N1", "N3", "ESCALONAMENTO_ACELERADO")]
    [InlineData("n1", "N5", "ESCALONAMENTO_EMERGENCIAL")]
    [InlineData("N2", "N2", "REABERTURA_MESMO_NIVEL")]
    [InlineData("N3", "N1", "DEVOLUCAO_NIVEL_INFERIOR")]
    [InlineData("X", "N1", "INDEFINIDO")]
    public void Salto_de_nivel(string origem, string destino, string esperado) =>
        Assert.Equal(esperado, Niveis.ClassificarSalto(origem, destino));

    [Theory]
    [InlineData(" n4 ", 4)]
    [InlineData("N6", 0)]
    [InlineData(null, 0)]
    public void Ordem_do_nivel(string? nivel, int esperado) => Assert.Equal(esperado, Niveis.Ordem(nivel));
}

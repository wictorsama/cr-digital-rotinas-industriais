using System.Net;
using System.Text.Json;

namespace CrDigital.IntegrationTests;

[Collection(BancoColecao.Nome)]
public class DashboardTests(BancoFixture banco)
{
    [Fact]
    public async Task Uma_medicao_por_indicador_com_override_e_meta_mais_recente()
    {
        var corpo = await banco.ObterJson("/api/dashboard/1");
        var snapshot = corpo.GetProperty("snapshots").ComId(2);
        var kpis = snapshot.GetProperty("kpis");
        var oee = kpis.ComId(4, "indicador_id");

        Assert.Equal([1L, 2L, 3L, 4L], kpis.Ids("indicador_id"));
        Assert.Equal(5, snapshot.Numero("total_medicoes"));
        Assert.Equal(2, oee.Numero("medicao_id"));
        Assert.Equal(90, oee.Numero("real"));
        Assert.Equal(80, oee.Numero("valor_efetivo"));
        Assert.Equal(88, oee.Numero("meta"));
        Assert.Equal("MES", oee.Texto("tipo_periodo"));
        Assert.Equal("AMARELO", oee.Texto("semaforo"));

        var delay = kpis.ComId(1, "indicador_id");
        Assert.Equal(8, delay.Numero("meta"));
        Assert.Equal("DIA", delay.Texto("tipo_periodo"));
        Assert.Equal(JsonValueKind.Null, delay.GetProperty("override_valor").ValueKind);
        Assert.Equal("VERMELHO", kpis.ComId(2, "indicador_id").Texto("semaforo"));
        Assert.Equal(1, corpo.Numero("consultas_sql"));
    }

    [Fact]
    public async Task Contrato_ordem_e_tendencia()
    {
        var corpo = await banco.ObterJson("/api/dashboard/1");
        var snapshots = corpo.GetProperty("snapshots");

        Assert.Equal(JsonTeste.Ordenadas("planta,tempo_ms,consultas_sql,saude_operacional,snapshots"), corpo.Chaves());
        Assert.Equal(JsonTeste.Ordenadas("id,nome,codigo"), corpo.GetProperty("planta").Chaves());
        Assert.Equal(JsonTeste.Ordenadas("id,planta_id,periodo,delay,speed_loss,waste,oee,tendencia,recalculado,total_medicoes,kpis"), snapshots[0].Chaves());
        Assert.Equal(JsonTeste.Ordenadas("medicao_id,indicador_id,nome,unidade,real,acumulado,override_valor,valor_efetivo,meta,tipo_periodo,origem,semaforo"), snapshots[0].GetProperty("kpis")[0].Chaves());
        Assert.Equal([3L, 2L, 1L], snapshots.Ids());
        Assert.Equal("QUEDA", snapshots.ComId(2).Texto("tendencia"));
        Assert.Equal("2026-03-09", snapshots.ComId(1).Texto("periodo"));
        Assert.Equal(0, snapshots.ComId(1).GetProperty("kpis").GetArrayLength());
        Assert.Equal(0, snapshots.ComId(1).Numero("total_medicoes"));
        // OEE médio 84 (+20), speed loss 3,67 (+7) e dois KPIs vermelhos (+12) = 39 pontos
        Assert.Equal("ATENCAO_REVISAR_N3", corpo.Texto("saude_operacional"));
    }

    [Theory]
    [InlineData("?dias=1", 1)]
    [InlineData("?dias=31", 3)]
    [InlineData("?dias=x", 3)]
    public async Task Janela_de_snapshots(string consulta, int quantidade) =>
        Assert.Equal(quantidade, (await banco.ObterJson("/api/dashboard/1" + consulta)).GetProperty("snapshots").GetArrayLength());

    [Fact]
    public async Task Planta_sem_snapshot()
    {
        var corpo = await banco.ObterJson("/api/dashboard/2");
        Assert.Equal(0, corpo.GetProperty("snapshots").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, corpo.GetProperty("saude_operacional").ValueKind);
    }

    [Fact]
    public async Task Erros()
    {
        Assert.Equal("Planta não encontrada", (await banco.ObterJson("/api/dashboard/99", HttpStatusCode.NotFound)).Texto("erro"));
        Assert.Equal("ID de planta inválido", (await banco.ObterJson("/api/dashboard/x", HttpStatusCode.BadRequest)).Texto("erro"));
    }
}

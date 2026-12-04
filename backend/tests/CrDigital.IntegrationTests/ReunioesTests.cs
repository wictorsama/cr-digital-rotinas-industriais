using System.Net;

namespace CrDigital.IntegrationTests;

[Collection(BancoColecao.Nome)]
public class ReunioesTests(BancoFixture banco)
{
    [Fact]
    public async Task Item_traz_o_contrato_do_legado_e_os_totais()
    {
        var corpo = await banco.ObterJson("/api/reunioes");
        var item = corpo.GetProperty("itens").ComId(1);

        Assert.Equal(JsonTeste.Ordenadas("id,planta_id,planta_nome,nivel,data_reuniao,dia_semana,inicio,fim,status,campo_timer_segundos,resumo_texto,total_participantes,total_presentes,total_piaps,total_planos_abertos,status_tempo"), item.Chaves());
        Assert.Equal(JsonTeste.Ordenadas("total,tempo_ms,consultas_sql,limit,offset,tem_mais,itens"), corpo.Chaves());
        Assert.Equal("Alfa (PL-01)", item.Texto("planta_nome"));
        Assert.Equal("2026-03-10", item.Texto("data_reuniao"));
        Assert.Equal("2026-03-10 07:00:00", item.Texto("inicio"));
        Assert.Equal(3, item.Numero("total_participantes"));
        Assert.Equal(2, item.Numero("total_presentes"));
        Assert.Equal(2, item.Numero("total_piaps"));
        Assert.Equal(1, item.Numero("total_planos_abertos"));
        Assert.Equal("ACIMA_DO_PREVISTO", item.Texto("status_tempo"));
        Assert.Equal(1, corpo.Numero("consultas_sql"));
        Assert.Equal(12, corpo.Numero("limit"));
        Assert.Equal("", corpo.GetProperty("itens").ComId(3).Texto("resumo_texto"));
    }

    [Theory]
    [InlineData("?plantaId=1&nivel=n2", new long[] { 2 })]
    [InlineData("?turno=A", new long[] { 1 })]
    [InlineData("?turno=tarde", new long[] { 2 })]
    [InlineData("?turno=C", new long[] { 3 })]
    [InlineData("?turno=Z", new long[] { 1, 2, 3 })]
    [InlineData("?ordem=desc", new long[] { 3, 2, 1 })]
    [InlineData("?offset=50", new long[] { })]
    public async Task Filtros(string consulta, long[] ids) =>
        Assert.Equal(ids, (await banco.ObterJson("/api/reunioes" + consulta)).GetProperty("itens").Ids());

    [Fact]
    public async Task Paginacao_informa_se_ha_mais()
    {
        var corpo = await banco.ObterJson("/api/reunioes?limit=2");
        Assert.Equal(2, corpo.Numero("total"));
        Assert.True(corpo.GetProperty("tem_mais").GetBoolean());
        Assert.False((await banco.ObterJson("/api/reunioes?limit=2&offset=2")).GetProperty("tem_mais").GetBoolean());
    }

    [Fact]
    public async Task Nivel_invalido()
    {
        var corpo = await banco.ObterJson("/api/reunioes?nivel=N9", HttpStatusCode.BadRequest);
        Assert.Equal("nivel inválido", corpo.Texto("erro"));
        Assert.Equal(5, corpo.GetProperty("valores_aceitos").GetArrayLength());
    }

    [Fact]
    public async Task Plantas()
    {
        var plantas = await banco.ObterJson("/api/plantas");
        Assert.Equal([1L, 2L], plantas.Ids());
        Assert.Equal(JsonTeste.Ordenadas("id,nome,codigo,ativa"), plantas[0].Chaves());
    }
}

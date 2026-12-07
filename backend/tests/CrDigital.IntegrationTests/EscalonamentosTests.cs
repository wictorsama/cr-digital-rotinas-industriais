using System.Net;
using System.Text.Json;

namespace CrDigital.IntegrationTests;

[Collection(BancoColecao.Nome)]
public class EscalonamentosTests(BancoFixture banco)
{
    private async Task<JsonElement> Itens(string consulta = "") =>
        (await banco.ObterJson("/api/escalonamentos" + consulta)).GetProperty("itens");

    [Fact]
    public async Task Cadeia_completa_e_anterior_imediato()
    {
        var corpo = await banco.ObterJson("/api/escalonamentos");
        var itens = corpo.GetProperty("itens");
        var topo = itens.ComId(4);

        Assert.Equal(JsonTeste.Ordenadas("id,piap_id,nivel_origem,nivel_destino,campo_escalonado_id,escalonamento_anterior,motivo,criado_em,piap_resumo,cadeia_anterior,tipo_movimento"), topo.Chaves());
        Assert.Equal(JsonTeste.Ordenadas("id,nivel_origem,nivel_destino"), topo.GetProperty("escalonamento_anterior").Chaves());
        Assert.Equal(JsonTeste.Ordenadas("problema,status,planta_id"), topo.GetProperty("piap_resumo").Chaves());
        Assert.Equal(3, topo.GetProperty("escalonamento_anterior").Numero("id"));
        Assert.Equal([3L, 2L, 1L], topo.GetProperty("cadeia_anterior").Ids());
        Assert.Equal("ESCALONAMENTO_DIRETO", topo.Texto("tipo_movimento"));
        Assert.Equal(1, corpo.Numero("consultas_sql"));

        var primeiro = itens.ComId(1);
        Assert.Equal(JsonValueKind.Null, primeiro.GetProperty("escalonamento_anterior").ValueKind);
        Assert.Equal(JsonValueKind.Null, primeiro.GetProperty("campo_escalonado_id").ValueKind);
        Assert.Equal(0, primeiro.GetProperty("cadeia_anterior").GetArrayLength());
    }

    [Fact]
    public async Task Ciclo_termina_sem_repetir_elo()
    {
        var itens = await Itens();
        Assert.Equal([11L], itens.ComId(10).GetProperty("cadeia_anterior").Ids());
        Assert.Equal([10L], itens.ComId(11).GetProperty("cadeia_anterior").Ids());
        Assert.Equal("DEVOLUCAO_NIVEL_INFERIOR", itens.ComId(11).Texto("tipo_movimento"));
    }

    [Fact]
    public async Task Anterior_inexistente()
    {
        var item = (await Itens()).ComId(12);
        Assert.Equal(999, item.Numero("campo_escalonado_id"));
        Assert.Equal(JsonValueKind.Null, item.GetProperty("escalonamento_anterior").ValueKind);
    }

    [Fact]
    public async Task Anterior_que_aponta_para_o_proprio_registro()
    {
        await banco.ExecutarSql("""
            INSERT INTO escalonamento (id, piap_id, nivel_origem, nivel_destino, campo_escalonado_id, motivo, criado_em)
            VALUES (13, 4, 'N2', 'N4', 13, 'Aponta para si', '2026-03-11 12:00:00')
            """);
        try
        {
            var item = (await Itens()).ComId(13);
            Assert.Equal(13, item.GetProperty("escalonamento_anterior").Numero("id"));
            Assert.Equal(0, item.GetProperty("cadeia_anterior").GetArrayLength());
        }
        finally
        {
            await banco.ExecutarSql("DELETE FROM escalonamento WHERE id = 13");
        }
    }

    [Theory]
    [InlineData("?nivelOrigem=n3", new long[] { 3, 11 })]
    [InlineData("?nivelOrigem=N1&nivelDestino=N3", new long[] { 10 })]
    [InlineData("?limit=2&offset=1", new long[] { 2, 3 })]
    public async Task Filtros(string consulta, long[] ids) => Assert.Equal(ids, (await Itens(consulta)).Ids());

    [Theory]
    [InlineData("?nivelOrigem=N0", "nivelOrigem inválido")]
    [InlineData("?nivelDestino=x", "nivelDestino inválido")]
    public async Task Nivel_invalido(string consulta, string mensagem) =>
        Assert.Equal(mensagem, (await banco.ObterJson("/api/escalonamentos" + consulta, HttpStatusCode.BadRequest)).Texto("erro"));
}

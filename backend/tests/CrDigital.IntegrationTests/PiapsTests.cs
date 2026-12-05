using System.Net;
using System.Text.Json;

namespace CrDigital.IntegrationTests;

[Collection(BancoColecao.Nome)]
public class PiapsTests(BancoFixture banco)
{
    [Fact]
    public async Task Item_completo_com_cadeia_comentarios_e_prioridade()
    {
        var corpo = await banco.ObterJson("/api/piaps");
        var item = corpo.GetProperty("itens").ComId(1);

        Assert.Equal(JsonTeste.Ordenadas("id,planta_id,reuniao_id,criado_por,problema,impacto,acao_imediata,top3,go_and_see,suporte_solicitado,status,criado_em,escalonamentos,comentarios,prioridade"), item.Chaves());
        Assert.Equal(JsonTeste.Ordenadas("id,nome,cargo"), item.GetProperty("criado_por").Chaves());
        Assert.Equal(JsonTeste.Ordenadas("id,nivel_origem,nivel_destino,campo_escalonado_id,motivo,criado_em"), item.GetProperty("escalonamentos")[0].Chaves());
        Assert.Equal(JsonTeste.Ordenadas("id,autor,texto,criado_em"), item.GetProperty("comentarios")[0].Chaves());
        Assert.Equal([1L, 2L, 3L, 4L], item.GetProperty("escalonamentos").Ids());
        Assert.Equal([7L, 6L, 5L, 4L, 3L], item.GetProperty("comentarios").Ids());
        Assert.Equal("N/A", item.GetProperty("comentarios")[0].Texto("autor"));
        Assert.Equal("Pessoa Dois", item.GetProperty("comentarios")[1].Texto("autor"));
        Assert.Equal("P0_IMEDIATA", item.Texto("prioridade"));
        Assert.Equal(1, corpo.Numero("consultas_sql"));
    }

    [Fact]
    public async Task Sem_autor_e_sem_filhos()
    {
        var itens = (await banco.ObterJson("/api/piaps")).GetProperty("itens");
        Assert.Equal(JsonValueKind.Null, itens.ComId(2).GetProperty("criado_por").ValueKind);
        var semFilhos = itens.ComId(3);
        Assert.Equal(0, semFilhos.GetProperty("escalonamentos").GetArrayLength());
        Assert.Equal(0, semFilhos.GetProperty("comentarios").GetArrayLength());
        Assert.Equal("", semFilhos.Texto("impacto"));
        Assert.Equal("P3_ROTINA", semFilhos.Texto("prioridade"));
    }

    [Theory]
    [InlineData("?status=aberto", new long[] { 1, 4 })]
    [InlineData("?top3=sim", new long[] { 1 })]
    [InlineData("?top3=0", new long[] { 2, 3, 4 })]
    [InlineData("?top3=talvez", new long[] { 1, 2, 3, 4 })]
    [InlineData("?ordem=desc&limit=2", new long[] { 4, 3 })]
    public async Task Filtros(string consulta, long[] ids) =>
        Assert.Equal(ids, (await banco.ObterJson("/api/piaps" + consulta)).GetProperty("itens").Ids());

    [Fact]
    public async Task Status_invalido() =>
        Assert.Equal("Filtro de status inválido",
            (await banco.ObterJson("/api/piaps?status=a%27b", HttpStatusCode.BadRequest)).Texto("erro"));
}

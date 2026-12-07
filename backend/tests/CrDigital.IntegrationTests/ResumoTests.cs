using System.Net;
using System.Text.Json;

namespace CrDigital.IntegrationTests;

[Collection(BancoColecao.Nome)]
public class ResumoTests(BancoFixture banco)
{
    private Task<JsonElement> Resumo(int id = 1) => banco.ObterJson($"/api/reunioes/{id}/resumo");

    [Fact]
    public async Task Contrato_de_cada_objeto()
    {
        var corpo = await Resumo();
        void Chaves(string esperado, JsonElement objeto) => Assert.Equal(JsonTeste.Ordenadas(esperado), objeto.Chaves());

        Chaves("tempo_ms,consultas_sql,reuniao,tempo_total_pilares_segundos,participantes,pilares,indicadores,planos_acao,piaps,comentarios", corpo);
        Chaves("id,planta_id,planta,nivel,data_reuniao,dia_semana,inicio,fim,status,campo_timer_segundos,resumo_texto", corpo.GetProperty("reuniao"));
        Chaves("nome,codigo", corpo.GetProperty("reuniao").GetProperty("planta"));
        Chaves("pessoa_id,nome,email,cargo,presente,papel", corpo.GetProperty("participantes")[0]);
        Chaves("pilar_id,descricao,ordem,timer_segundos,observacao", corpo.GetProperty("pilares")[0]);
        Chaves("id,indicador_id,nome,unidade,periodo,real,acumulado,override_valor,valor_efetivo,origem,semaforo,meta", corpo.GetProperty("indicadores")[0]);
        var plano = corpo.GetProperty("planos_acao")[0];
        Chaves("id,dono,descricao,prazo,status,semaforo,concluido,comentarios", plano);
        Chaves("id,nome,cargo", plano.GetProperty("dono"));
        Chaves("texto,criado_em", plano.GetProperty("comentarios")[0]);
        var piap = corpo.GetProperty("piaps")[0];
        Chaves("id,criado_por_id,criado_por,problema,impacto,acao_imediata,top3,go_and_see,suporte_solicitado,status,criado_em,escalonamentos", piap);
        Chaves("id,nivel_origem,nivel_destino,campo_escalonado_id,motivo", piap.GetProperty("escalonamentos")[0]);
        Chaves("id,autor,texto,criado_em", corpo.GetProperty("comentarios")[0]);
        Assert.Equal(1, corpo.Numero("consultas_sql"));
    }

    [Fact]
    public async Task Conteudo_ordenado_com_regras_aplicadas()
    {
        var corpo = await Resumo();

        Assert.Equal([1L, 2L, 3L], corpo.GetProperty("participantes").Ids("pessoa_id"));
        Assert.Equal("PARTICIPANTE", corpo.GetProperty("participantes").ComId(3, "pessoa_id").Texto("papel"));
        Assert.Equal([2L, 1L], corpo.GetProperty("pilares").Ids("pilar_id"));
        Assert.Equal(250, corpo.Numero("tempo_total_pilares_segundos"));

        // Reunião 1 tem as medições 1 a 4; o OEE com override 80 aparece em amarelo.
        var indicadores = corpo.GetProperty("indicadores");
        Assert.Equal([1L, 2L, 3L, 4L], indicadores.Ids());
        Assert.Equal("AMARELO", indicadores.ComId(2).Texto("semaforo"));
        Assert.Equal(88, indicadores.ComId(2).Numero("meta"));
        Assert.Equal(8, indicadores.ComId(3).Numero("meta"));
        Assert.Equal(10, indicadores.ComId(4).Numero("meta"));

        var planos = corpo.GetProperty("planos_acao");
        Assert.Equal(JsonValueKind.Null, planos.ComId(2).GetProperty("dono").ValueKind);
        Assert.Equal("", planos.ComId(3).Texto("prazo"));

        var piaps = corpo.GetProperty("piaps");
        Assert.Equal([1L, 2L], piaps.Ids());
        Assert.Equal([1L, 2L, 3L, 4L], piaps.ComId(1).GetProperty("escalonamentos").Ids());
        Assert.Equal(JsonValueKind.Null, piaps.ComId(2).GetProperty("criado_por_id").ValueKind);

        var comentarios = corpo.GetProperty("comentarios");
        Assert.Equal([21L, 22L], comentarios.Ids());
        Assert.Equal("N/A", comentarios.ComId(22).Texto("autor"));
    }

    [Fact]
    public async Task Override_com_virgula_e_texto_nao_numerico_passam_pela_rota()
    {
        await banco.ExecutarSql("""
            INSERT INTO indicador_valor (id, planta_id, reuniao_id, indicador_id, periodo, real, acumulado, override_valor, origem, payload) VALUES
             (901, 2, 3, 1, '2026-03-11', 3, 3, '4,49', 'OVERRIDE_MANUAL', NULL),
             (902, 2, 3, 2, '2026-03-11', 12, 12, 'NaN', 'OVERRIDE_MANUAL', NULL)
            """);
        try
        {
            var indicadores = (await banco.ObterJson("/api/reunioes/3/resumo")).GetProperty("indicadores");
            Assert.Equal(4.49, indicadores.ComId(901).Numero("valor_efetivo"));
            Assert.Equal(12, indicadores.ComId(902).Numero("valor_efetivo"));
        }
        finally
        {
            await banco.ExecutarSql("DELETE FROM indicador_valor WHERE id IN (901, 902)");
        }
    }

    [Fact]
    public async Task Piap_traz_o_autor_mesmo_que_nao_tenha_participado_da_reuniao()
    {
        // A reunião 2 não tem presença registrada; o PIAP 3 foi criado pela pessoa 2.
        var autor = (await Resumo(2)).GetProperty("piaps").ComId(3).GetProperty("criado_por");

        Assert.Equal(2, autor.Numero("id"));
        Assert.Equal("Pessoa Dois", autor.Texto("nome"));
        Assert.Equal("Técnico de Processo", autor.Texto("cargo"));
        Assert.Equal(JsonValueKind.Null, (await Resumo()).GetProperty("piaps").ComId(2).GetProperty("criado_por").ValueKind);
    }

    [Fact]
    public async Task Reuniao_sem_filhos()
    {
        var corpo = await Resumo(3);
        foreach (var lista in new[] { "participantes", "pilares", "indicadores", "planos_acao", "piaps", "comentarios" })
            Assert.Equal(0, corpo.GetProperty(lista).GetArrayLength());
        Assert.Equal(0, corpo.Numero("tempo_total_pilares_segundos"));
    }

    [Fact]
    public async Task Erros()
    {
        Assert.Equal("Reunião não encontrada",
            (await banco.ObterJson("/api/reunioes/999/resumo", HttpStatusCode.NotFound)).Texto("erro"));
        Assert.Equal("ID de reunião inválido",
            (await banco.ObterJson("/api/reunioes/abc/resumo", HttpStatusCode.BadRequest)).Texto("erro"));
    }
}

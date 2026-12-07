using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CrDigital.UnitTests.Api;

public class DocumentacaoTests(WebApplicationFactory<Program> fabrica) : IClassFixture<WebApplicationFactory<Program>>
{
    private async Task<JsonElement> Documento()
    {
        var resposta = await fabrica.CreateClient().GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement.Clone();
    }

    [Fact]
    public async Task Documento_lista_so_as_rotas_da_api()
    {
        var rotas = (await Documento()).GetProperty("paths").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);

        Assert.Equal(
        [
            "/api/dashboard/{plantaId}", "/api/escalonamentos", "/api/piaps", "/api/plantas",
            "/api/reunioes", "/api/reunioes/{id}/resumo", "/health"
        ], rotas);
    }

    [Fact]
    public async Task Parametros_tem_descricao_e_respostas_tem_formato()
    {
        var operacao = (await Documento()).GetProperty("paths").GetProperty("/api/reunioes").GetProperty("get");
        var parametros = operacao.GetProperty("parameters").EnumerateArray().ToList();

        Assert.Equal(["plantaId", "nivel", "turno", "limit", "offset", "ordem"],
            parametros.Select(p => p.GetProperty("name").GetString()));
        Assert.All(parametros, p => Assert.False(string.IsNullOrWhiteSpace(p.GetProperty("description").GetString())));
        Assert.False(string.IsNullOrWhiteSpace(operacao.GetProperty("summary").GetString()));

        var respostas = operacao.GetProperty("responses");
        Assert.True(respostas.GetProperty("200").GetProperty("content").GetProperty("application/json").TryGetProperty("schema", out _));
        Assert.True(respostas.TryGetProperty("400", out _));
        Assert.True(respostas.TryGetProperty("503", out _));
    }

    [Fact]
    public async Task Tela_do_swagger_responde()
    {
        var resposta = await fabrica.CreateClient().GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("text/html", resposta.Content.Headers.ContentType?.MediaType);
    }
}

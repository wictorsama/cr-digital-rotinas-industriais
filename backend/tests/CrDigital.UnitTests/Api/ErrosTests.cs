using System.Net;
using System.Text.Json;
using CrDigital.Api;
using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Repositorios;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace CrDigital.UnitTests.Api;

public class ErrosTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _fabrica;

    public ErrosTests(WebApplicationFactory<Program> fabrica) => _fabrica = fabrica;

    private sealed class SaudeFalsa(Exception? falha) : ISaudeRepositorio
    {
        public Task VerificarAsync(CancellationToken ct) => falha is null ? Task.CompletedTask : Task.FromException(falha);
    }

    private HttpClient Cliente(Exception? falha = null) => _fabrica
        .WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<ISaudeRepositorio>(new SaudeFalsa(falha))))
        .CreateClient();

    private static async Task<(HttpStatusCode, Dictionary<string, string>)> Ler(Task<HttpResponseMessage> chamada)
    {
        var resposta = await chamada;
        var corpo = JsonSerializer.Deserialize<Dictionary<string, string>>(await resposta.Content.ReadAsStringAsync())!;
        return (resposta.StatusCode, corpo);
    }

    [Fact]
    public async Task Health_com_banco_disponivel()
    {
        var (status, corpo) = await Ler(Cliente().GetAsync("/health"));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(new Dictionary<string, string> { ["status"] = "ok", ["servico"] = "cr-digital-api", ["banco"] = "postgres" }, corpo);
    }

    [Fact]
    public async Task Health_com_banco_fora_responde_503()
    {
        var (status, corpo) = await Ler(Cliente(new NpgsqlException("sem conexão")).GetAsync("/health/"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal(new Dictionary<string, string> { ["status"] = "erro", ["servico"] = "cr-digital-api", ["banco"] = "offline" }, corpo);
    }

    [Fact]
    public async Task Metodo_diferente_de_get_responde_405()
    {
        var (status, corpo) = await Ler(Cliente().PostAsync("/health", null));
        Assert.Equal(HttpStatusCode.MethodNotAllowed, status);
        Assert.Equal(new Dictionary<string, string> { ["erro"] = "Método não permitido", ["metodo_recebido"] = "POST" }, corpo);
    }

    [Theory]
    [InlineData("/nada")]
    [InlineData("/nada.json")]
    public async Task Rota_desconhecida_responde_404(string caminho)
    {
        var (status, corpo) = await Ler(Cliente().GetAsync(caminho));
        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Equal(new Dictionary<string, string> { ["erro"] = "Rota não encontrada", ["caminho"] = caminho }, corpo);
    }

    [Theory]
    [InlineData("/api/reunioes", "Erro ao listar reuniões")]
    [InlineData("/api/dashboard/1", "Erro ao carregar dashboard da planta")]
    [InlineData("/api/piaps", "Erro ao consultar PIAPS")]
    [InlineData("/api/escalonamentos", "Erro ao consultar escalonamentos")]
    [InlineData("/api/reunioes/1/resumo", "Erro ao montar resumo da reunião")]
    [InlineData("/api/plantas", "Erro interno")]
    public void Falha_inesperada_nao_expoe_detalhe(string caminho, string mensagem)
    {
        var (status, corpo) = Erros.Mapear(new InvalidOperationException("segredo"), caminho);
        Assert.Equal(500, status);
        Assert.Equal(new ErroResposta(mensagem), corpo);
    }

    private sealed class PiapsComDefeito : IPiapsRepositorio
    {
        public Task<PiapsDados> ListarAsync(FiltroPiaps filtro, Pagina pagina, CancellationToken ct) =>
            Task.FromException<PiapsDados>(new InvalidOperationException("segredo"));
    }

    [Fact]
    public async Task Falha_inesperada_pela_rota_responde_500_sem_detalhe()
    {
        var cliente = _fabrica
            .WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<IPiapsRepositorio>(new PiapsComDefeito())))
            .CreateClient();

        var (status, corpo) = await Ler(cliente.GetAsync("/api/piaps"));

        Assert.Equal(HttpStatusCode.InternalServerError, status);
        Assert.Equal(new Dictionary<string, string> { ["erro"] = "Erro ao consultar PIAPS" }, corpo);
    }

    [Fact]
    public void Consulta_que_estoura_o_tempo_tem_mensagem_propria() =>
        Assert.Equal((503, new ErroResposta("Consulta excedeu o tempo limite")),
            Erros.Mapear(new ConsultaExcedidaException(new TimeoutException()), "/api/piaps"));

    [Fact]
    public void Falha_de_conexao_responde_503()
    {
        Assert.Equal((503, new ErroResposta("Banco indisponível")), Erros.Mapear(new NpgsqlException("x"), "/api/piaps"));
        Assert.Equal(503, Erros.Mapear(new TimeoutException(), "/api/piaps").Status);
    }

    [Fact]
    public void Erro_de_sql_responde_500() =>
        Assert.Equal(500, Erros.Mapear(new PostgresException("x", "ERROR", "ERROR", "42601"), "/api/piaps").Status);

    [Fact]
    public void Parametro_invalido_responde_400()
    {
        var corpo = new ErroResposta("limit inválido");
        Assert.Equal((400, corpo), Erros.Mapear(new ParametroInvalidoException(corpo), "/api/piaps"));
    }
}

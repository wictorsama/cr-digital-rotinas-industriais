using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using Testcontainers.PostgreSql;

namespace CrDigital.IntegrationTests;

/// <summary>PostgreSQL em container com o esquema real, os índices e uma massa pequena e controlada.</summary>
public sealed class BancoFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("pgr_teste")
        .WithUsername("pgr_dev")
        .WithPassword("pgr_dev_password")
        .Build();

    private WebApplicationFactory<Program>? _fabrica;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        var raiz = RaizDoRepositorio();
        await using var conexao = new NpgsqlConnection(_container.GetConnectionString());
        await conexao.OpenAsync();
        foreach (var arquivo in new[]
                 {
                     Path.Combine(raiz, "sql", "schema.sql"),
                     Path.Combine(raiz, "sql", "indices.sql"),
                     Path.Combine(AppContext.BaseDirectory, "dados.sql")
                 })
        {
            var sql = await File.ReadAllTextAsync(arquivo);
            if (string.IsNullOrWhiteSpace(sql)) continue;
            await using var comando = new NpgsqlCommand(sql, conexao);
            await comando.ExecuteNonQueryAsync();
        }

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseSetting("PGR_DB_HOST", _container.Hostname)
            .UseSetting("PGR_DB_PORT", _container.GetMappedPublicPort(5432).ToString()));
    }

    public HttpClient CriarCliente() => _fabrica!.CreateClient();

    public string ConnectionString => _container.GetConnectionString();

    /// <summary>Para linhas que um teste precisa só para si; quem insere remove ao terminar.</summary>
    public async Task ExecutarSql(string sql)
    {
        await using var conexao = new NpgsqlConnection(ConnectionString);
        await conexao.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexao);
        await comando.ExecuteNonQueryAsync();
    }

    public async Task<JsonElement> ObterJson(string caminho, HttpStatusCode esperado = HttpStatusCode.OK)
    {
        var resposta = await CriarCliente().GetAsync(caminho);
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.True(resposta.StatusCode == esperado, $"{caminho} => {(int)resposta.StatusCode}: {corpo}");
        return JsonDocument.Parse(corpo).RootElement.Clone();
    }

    public async Task DisposeAsync()
    {
        if (_fabrica is not null) await _fabrica.DisposeAsync();
        await _container.DisposeAsync();
    }

    private static string RaizDoRepositorio()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null && !File.Exists(Path.Combine(pasta.FullName, "sql", "schema.sql")))
            pasta = pasta.Parent;
        return pasta?.FullName ?? throw new DirectoryNotFoundException("sql/schema.sql não encontrado");
    }
}

[CollectionDefinition(Nome)]
public sealed class BancoColecao : ICollectionFixture<BancoFixture>
{
    public const string Nome = "banco";
}

public static class JsonTeste
{
    public static string[] Chaves(this JsonElement objeto) => objeto.EnumerateObject().Select(p => p.Name).Order().ToArray();

    public static string[] Ordenadas(string lista) => lista.Split(',').Order().ToArray();

    public static long[] Ids(this JsonElement lista, string campo = "id") =>
        lista.EnumerateArray().Select(i => i.GetProperty(campo).GetInt64()).ToArray();

    public static JsonElement ComId(this JsonElement lista, long id, string campo = "id") =>
        lista.EnumerateArray().Single(i => i.GetProperty(campo).GetInt64() == id);

    public static string? Texto(this JsonElement objeto, string campo) => objeto.GetProperty(campo).GetString();

    public static double Numero(this JsonElement objeto, string campo) => objeto.GetProperty(campo).GetDouble();
}

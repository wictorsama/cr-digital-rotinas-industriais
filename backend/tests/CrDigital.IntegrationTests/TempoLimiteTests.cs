using CrDigital.Core.Repositorios;
using CrDigital.Infrastructure;
using Npgsql;

namespace CrDigital.IntegrationTests;

[Collection(BancoColecao.Nome)]
public class TempoLimiteTests(BancoFixture banco)
{
    [Fact]
    public async Task Consulta_demorada_nao_e_tratada_como_banco_fora()
    {
        var conexao = new NpgsqlConnectionStringBuilder(banco.ConnectionString) { CommandTimeout = 1 };
        await using var fonte = NpgsqlDataSource.Create(conexao.ConnectionString);
        var executor = new ExecutorSql(fonte);

        await Assert.ThrowsAsync<ConsultaExcedidaException>(() => executor.ExecutarAsync(
            "SELECT pg_sleep(5)", null, async r => (await r.ReadAsync()).Count(), CancellationToken.None));
    }
}

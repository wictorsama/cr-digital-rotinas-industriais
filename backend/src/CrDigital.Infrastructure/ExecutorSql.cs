using CrDigital.Core.Repositorios;
using Dapper;
using Npgsql;

namespace CrDigital.Infrastructure;

/// <summary>Único caminho até o banco. Conta os comandos enviados durante a requisição.</summary>
public sealed class ExecutorSql(NpgsqlDataSource fonte)
{
    public int Comandos { get; private set; }

    public async Task<T> ExecutarAsync<T>(string sql, object? parametros,
        Func<SqlMapper.GridReader, Task<T>> ler, CancellationToken ct)
    {
        await using var conexao = await fonte.OpenConnectionAsync(ct);
        Comandos++;
        // Só a execução é traduzida: um tempo esgotado ao conectar continua sendo banco indisponível.
        try
        {
            await using var resultados = await conexao.QueryMultipleAsync(
                new CommandDefinition(sql, parametros, cancellationToken: ct));
            return await ler(resultados);
        }
        catch (NpgsqlException falha) when (falha.InnerException is TimeoutException)
        {
            throw new ConsultaExcedidaException(falha);
        }
    }
}

using CrDigital.Core.Repositorios;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

public sealed class SaudeRepositorio(ExecutorSql executor) : ISaudeRepositorio
{
    public Task VerificarAsync(CancellationToken ct) =>
        executor.ExecutarAsync("SELECT 1", null, r => r.ReadSingleAsync<int>(), ct);
}

using CrDigital.Core.Dados;
using CrDigital.Core.Repositorios;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

public sealed class PlantasRepositorio(ExecutorSql executor) : IPlantasRepositorio
{
    public Task<IReadOnlyList<Planta>> ListarAsync(CancellationToken ct) =>
        executor.ExecutarAsync<IReadOnlyList<Planta>>(
            "SELECT id, nome, codigo, coalesce(ativa, false) AS ativa FROM planta ORDER BY id", null,
            async r => (await r.ReadAsync<Planta>()).AsList(), ct);
}

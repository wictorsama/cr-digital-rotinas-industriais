using CrDigital.Core.Dados;

namespace CrDigital.Core.Repositorios;

public interface IDashboardRepositorio
{
    /// <summary>Nulo quando a planta não existe.</summary>
    Task<DashboardDados?> ObterAsync(int plantaId, int quantidadeSnapshots, CancellationToken ct);
}

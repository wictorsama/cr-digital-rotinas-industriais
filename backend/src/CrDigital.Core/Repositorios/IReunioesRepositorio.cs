using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;

namespace CrDigital.Core.Repositorios;

public interface IReunioesRepositorio
{
    /// <summary>Devolve até <c>Limit + 1</c> linhas.</summary>
    Task<IReadOnlyList<ReuniaoLinha>> ListarAsync(FiltroReunioes filtro, Pagina pagina, CancellationToken ct);

    /// <summary>Nulo quando a reunião não existe.</summary>
    Task<ResumoDados?> ObterResumoAsync(long id, CancellationToken ct);
}

public interface IPlantasRepositorio
{
    Task<IReadOnlyList<Planta>> ListarAsync(CancellationToken ct);
}

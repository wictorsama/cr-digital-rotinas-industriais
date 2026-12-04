using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;

namespace CrDigital.Core.Repositorios;

public interface IEscalonamentosRepositorio
{
    /// <summary>Devolve até <c>Limit + 1</c> escalonamentos e os elos anteriores de cada um.</summary>
    Task<EscalonamentosDados> ListarAsync(FiltroEscalonamentos filtro, Pagina pagina, CancellationToken ct);
}

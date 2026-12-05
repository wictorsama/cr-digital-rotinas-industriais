using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;

namespace CrDigital.Core.Repositorios;

public interface IPiapsRepositorio
{
    /// <summary>Devolve até <c>Limit + 1</c> PIAPS, com os escalonamentos e os comentários deles.</summary>
    Task<PiapsDados> ListarAsync(FiltroPiaps filtro, Pagina pagina, CancellationToken ct);
}

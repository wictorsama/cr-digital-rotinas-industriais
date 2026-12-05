using CrDigital.Core.Contratos;

namespace CrDigital.Core.Montagem;

public static class Paginador
{
    /// <summary>Os repositórios buscam uma linha além do limite; ela só serve para indicar que há mais.</summary>
    public static ListaPaginada<T> Montar<T>(IReadOnlyList<T> linhasComExtra, Pagina pagina, long tempoMs, int consultas)
    {
        var itens = linhasComExtra.Take(pagina.Limit).ToList();
        return new(itens.Count, tempoMs, consultas, pagina.Limit, pagina.Offset, linhasComExtra.Count > pagina.Limit, itens);
    }
}

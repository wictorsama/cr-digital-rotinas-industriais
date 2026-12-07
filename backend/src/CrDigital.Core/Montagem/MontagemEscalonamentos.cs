using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Regras;

namespace CrDigital.Core.Montagem;

public static class MontagemEscalonamentos
{
    public static IReadOnlyList<EscalonamentoItem> Itens(EscalonamentosDados dados)
    {
        var elos = dados.Elos.ToLookup(e => e.Raiz);
        return dados.Itens.Select(e =>
        {
            var cadeia = elos[e.Id].OrderBy(x => x.Profundidade)
                .Select(x => new Elo(x.Id, x.NivelOrigem, x.NivelDestino)).ToList();
            return new EscalonamentoItem(
                e.Id, e.PiapId, e.NivelOrigem, e.NivelDestino, e.CampoEscalonadoId, cadeia.FirstOrDefault(),
                e.Motivo, e.CriadoEm,
                e.PiapPlantaId is { } planta ? new PiapResumo(e.PiapProblema, e.PiapStatus, planta) : null,
                // Um registro que aponta para si é o próprio anterior, mas não faz parte da cadeia.
                cadeia.Where(x => x.Id != e.Id).ToList(), Niveis.ClassificarSalto(e.NivelOrigem, e.NivelDestino));
        }).ToList();
    }
}

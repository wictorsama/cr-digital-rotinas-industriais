using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Regras;

namespace CrDigital.Core.Montagem;

public static class MontagemPiaps
{
    public static IReadOnlyList<PiapItem> Itens(PiapsDados dados)
    {
        var escalonamentos = dados.Escalonamentos.ToLookup(e => e.PiapId);
        var comentarios = dados.Comentarios.ToLookup(c => c.EntidadeId);
        return dados.Piaps.Select(p => Item(p, escalonamentos[p.Id].ToList(), comentarios[p.Id])).ToList();
    }

    public static ComentarioItem Comentario(ComentarioLinha c) => new(c.Id, c.Autor ?? "N/A", c.Texto, c.CriadoEm);

    public static PessoaResumo? Autor(PiapDados p) =>
        p.CriadoPor is { } id && p.AutorNome is not null ? new PessoaResumo(id, p.AutorNome, p.AutorCargo) : null;

    private static PiapItem Item(PiapLinha p, IReadOnlyList<EscalonamentoDados> cadeia, IEnumerable<ComentarioLinha> comentarios)
    {
        var maiorNivel = cadeia.Select(e => Niveis.Ordem(e.NivelDestino)).Append(1).Max();
        return new PiapItem(
            p.Id, p.PlantaId, p.ReuniaoId,
            Autor(p),
            p.Problema, p.Impacto, p.AcaoImediata, p.Top3, p.GoAndSee, p.SuporteSolicitado, p.Status, p.CriadoEm,
            cadeia.Select(e => new EscalonamentoDoPiap(
                e.Id, e.NivelOrigem, e.NivelDestino, e.CampoEscalonadoId, e.Motivo, e.CriadoEm)).ToList(),
            comentarios.Select(Comentario).ToList(),
            PrioridadePiap.Calcular(p.Top3, p.GoAndSee, p.SuporteSolicitado, p.Status, cadeia.Count, maiorNivel, p.Impacto));
    }
}

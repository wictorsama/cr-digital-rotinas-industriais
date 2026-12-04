using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Regras;

namespace CrDigital.Core.Montagem;

public static class MontagemResumo
{
    public static ResumoResposta Montar(ResumoDados dados, long tempoMs, int consultas)
    {
        var r = dados.Reuniao;
        var reuniao = new ReuniaoDetalhe(
            r.Id, r.PlantaId, r.PlantaNome is null ? null : new PlantaDaReuniao(r.PlantaNome, r.PlantaCodigo),
            r.Nivel, r.DataReuniao, r.DiaSemana, r.Inicio, r.Fim, r.Status, r.CampoTimerSegundos, r.ResumoTexto);

        var comentariosDosPlanos = dados.ComentariosDosPlanos.ToLookup(c => c.EntidadeId);
        var escalonamentos = dados.Escalonamentos.ToLookup(e => e.PiapId);

        return new ResumoResposta(
            tempoMs, consultas, reuniao,
            dados.Pilares.Sum(p => p.TimerSegundos),
            dados.Participantes.Select(p => new Participante(
                p.PessoaId, p.Nome ?? "Desconhecido", p.Email, p.Cargo, p.Presente, p.Papel ?? "PARTICIPANTE")).ToList(),
            dados.Pilares.Select(p => new PilarItem(
                p.PilarId, p.Descricao ?? "Pilar", p.Ordem, p.TimerSegundos, p.Observacao)).ToList(),
            dados.Indicadores.Select(Indicador).ToList(),
            dados.Planos.Select(p => Plano(p, comentariosDosPlanos[p.Id])).ToList(),
            dados.Piaps.Select(p => Piap(p, escalonamentos[p.Id])).ToList(),
            dados.Comentarios.Select(MontagemPiaps.Comentario).ToList());
    }

    private static IndicadorDaReuniao Indicador(IndicadorReuniaoLinha i)
    {
        var (substituto, efetivo) = Indicadores.ValorEfetivo(i.Real, i.OverrideValor);
        // Mesma regra do dashboard para os dois lados concordarem sobre a cor.
        var cor = i.Nome is null ? Semaforo.Verde : Semaforo.Calcular(i.Nome, efetivo, i.LimiteVerde, i.LimiteAmarelo);
        return new IndicadorDaReuniao(
            i.Id, i.IndicadorId, i.Nome ?? "KPI", i.Unidade ?? "%", i.Periodo, i.Real, i.Acumulado,
            substituto, efetivo, i.Origem, cor, Metas.Resolver(i.MetaValor, i.IndicadorMeta));
    }

    private static PlanoItem Plano(PlanoLinha p, IEnumerable<ComentarioLinha> comentarios) => new(
        p.Id,
        p.DonoId is { } dono && p.DonoNome is not null ? new PessoaResumo(dono, p.DonoNome, p.DonoCargo) : null,
        p.Descricao, p.Prazo, p.Status, p.Semaforo, p.Concluido,
        comentarios.Select(c => new ComentarioDoPlano(c.Texto, c.CriadoEm)).ToList());

    private static PiapDaReuniao Piap(PiapDados p, IEnumerable<EscalonamentoDados> cadeia) => new(
        p.Id, p.CriadoPor, MontagemPiaps.Autor(p), p.Problema, p.Impacto, p.AcaoImediata, p.Top3, p.GoAndSee, p.SuporteSolicitado,
        p.Status, p.CriadoEm,
        cadeia.Select(e => new EscalonamentoNoResumo(e.Id, e.NivelOrigem, e.NivelDestino, e.CampoEscalonadoId, e.Motivo)).ToList());
}

import { useId } from 'react'
import { Link } from 'react-router'
import type { Cor, Piap } from '../api/tipos'
import { formatarDataHora, rotular } from '../formato'
import { Semaforo } from './Semaforo'

const COR_DA_PRIORIDADE: Record<string, Cor> = {
  P0_IMEDIATA: 'VERMELHO',
  P1_ALTA: 'VERMELHO',
  P2_MEDIA: 'AMARELO',
  P3_ROTINA: 'VERDE',
}

export function CartaoPiap({ piap }: { piap: Piap }) {
  const titulo = useId()
  const marcadores = [
    piap.top3 && 'Top 3',
    piap.go_and_see && 'Go and See',
    piap.suporte_solicitado && 'Suporte solicitado',
  ].filter((m): m is string => Boolean(m))

  return (
    <article className="cartao piap" aria-labelledby={titulo}>
      <header>
        <p className="secundario">#{piap.id} · <Link to={`/reunioes/${piap.reuniao_id}`}>Reunião #{piap.reuniao_id}</Link> · {rotular(piap.status)}</p>
        <Semaforo cor={COR_DA_PRIORIDADE[piap.prioridade] ?? 'AMARELO'} rotulo={rotular(piap.prioridade)} />
      </header>
      <h2 id={titulo}>{piap.problema}</h2>
      {marcadores.length > 0 && <p className="marcadores">{marcadores.map((m) => <span key={m} className="marcador">{m}</span>)}</p>}
      <p>Impacto: {piap.impacto || '—'}</p>
      <p>Ação imediata: {piap.acao_imediata || '—'}</p>
      <p className="secundario">
        Autor: {piap.criado_por?.nome ?? 'N/A'}{piap.criado_por?.cargo && ` (${piap.criado_por.cargo})`} · {formatarDataHora(piap.criado_em)}
      </p>

      <h3>Escalonamentos</h3>
      {piap.escalonamentos.length === 0 ? (
        <p className="secundario">Sem escalonamentos.</p>
      ) : (
        <ul className="lista">
          {piap.escalonamentos.map((e) => (
            <li key={e.id}><strong>{e.nivel_origem} → {e.nivel_destino}</strong> <span className="secundario">{e.motivo}</span></li>
          ))}
        </ul>
      )}

      <h3>Comentários recentes</h3>
      {piap.comentarios.length === 0 ? (
        <p className="secundario">Sem comentários.</p>
      ) : (
        <ul className="lista">
          {piap.comentarios.map((c) => (
            <li key={c.id}><p>{c.texto}</p><p className="secundario">{c.autor} · {formatarDataHora(c.criado_em)}</p></li>
          ))}
        </ul>
      )}
    </article>
  )
}

import { Link } from 'react-router'
import type { Pagina, Reuniao } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { formatarData, formatarDuracao } from '../formato'
import { Icone } from './Icone'
import { SituacaoTempo } from './SituacaoTempo'

export function ReunioesRecentes({ planta }: { planta: string }) {
  const consulta = useConsulta<Pagina<Reuniao>>(`/api/reunioes?plantaId=${encodeURIComponent(planta)}&limit=3&ordem=desc`)
  const itens = consulta.dados?.itens ?? []

  return (
    <section className="cartao recentes" aria-labelledby="titulo-recentes">
      <header><h2 id="titulo-recentes" className="com-icone"><Icone nome="reuniao" />Reuniões recentes</h2></header>
      {consulta.carregando ? (
        <p className="secundario">Buscando reuniões…</p>
      ) : consulta.erro ? (
        <p className="secundario">Reuniões indisponíveis no momento.</p>
      ) : itens.length === 0 ? (
        <p className="secundario">Nenhuma reunião nesta planta.</p>
      ) : (
        <div className="pilha">
          {itens.map((r) => (
            <div key={r.id} className="bloco-interno linha">
              <div>
                <Link to={`/reunioes/${r.id}`}>{r.nivel} · {formatarData(r.data_reuniao)}</Link>
                <p className="secundario">{formatarDuracao(r.campo_timer_segundos)}</p>
              </div>
              <SituacaoTempo codigo={r.status_tempo} />
            </div>
          ))}
        </div>
      )}
    </section>
  )
}

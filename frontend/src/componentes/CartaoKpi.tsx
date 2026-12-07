import type { Kpi } from '../api/tipos'
import { comUnidade } from '../formato'
import { Icone, type NomeDoIcone } from './Icone'
import { Semaforo } from './Semaforo'

const ICONES: Record<string, NomeDoIcone> = { OEE: 'oee', Delay: 'delay', 'Speed Loss': 'speed', Waste: 'waste' }

function Minilinha({ valores }: { valores: number[] }) {
  const minimo = Math.min(...valores)
  const amplitude = Math.max(...valores) - minimo || 1
  const pontos = valores.map((v, i) => `${(i * 100) / (valores.length - 1)},${28 - ((v - minimo) / amplitude) * 26}`).join(' ')
  return (
    <svg className="minilinha" viewBox="0 0 100 30" preserveAspectRatio="none" aria-hidden="true">
      <polyline data-testid="minilinha" points={pontos} />
    </svg>
  )
}

export function CartaoKpi({ nome, kpi, serie = [] }: { nome: string; kpi?: Kpi; serie?: number[] }) {
  return (
    <article className="cartao kpi" aria-label={nome}>
      <header>
        <h2 className="com-icone"><Icone nome={ICONES[nome] ?? 'oee'} />{nome}</h2>
        {kpi && <Semaforo cor={kpi.semaforo} />}
      </header>
      {kpi ? (
        <>
          <p className="kpi-valor">{comUnidade(kpi.valor_efetivo, kpi.unidade)}</p>
          <p className="secundario">Meta {comUnidade(kpi.meta, kpi.unidade)}</p>
          <p className="secundario">Acumulado {comUnidade(kpi.acumulado, kpi.unidade)}</p>
          {kpi.override_valor !== null && (
            <p className="marcador" title={`Valor medido: ${comUnidade(kpi.real, kpi.unidade)}`}>Override</p>
          )}
        </>
      ) : (
        <p className="secundario">Sem medição no dia</p>
      )}
      {serie.length > 1 && <Minilinha valores={serie} />}
    </article>
  )
}

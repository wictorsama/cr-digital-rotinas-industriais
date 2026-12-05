import type { Kpi } from '../api/tipos'
import { comUnidade } from '../formato'
import { Semaforo } from './Semaforo'

export function CartaoKpi({ nome, kpi }: { nome: string; kpi?: Kpi }) {
  return (
    <article className="cartao kpi" aria-label={nome}>
      <header>
        <h2>{nome}</h2>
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
    </article>
  )
}

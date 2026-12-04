import type { Pilar } from '../api/tipos'
import { formatarDuracao } from '../formato'

export function BarraPilar({ pilar, maior }: { pilar: Pilar; maior: number }) {
  const largura = maior > 0 ? (pilar.timer_segundos / maior) * 100 : 0
  return (
    <li className="pilar">
      <strong>{pilar.descricao}</strong>
      <span className="trilho" aria-hidden="true"><span style={{ width: `${largura}%` }} /></span>
      <span className="numerico">{formatarDuracao(pilar.timer_segundos)}</span>
      {pilar.observacao && <p className="secundario">{pilar.observacao}</p>}
    </li>
  )
}

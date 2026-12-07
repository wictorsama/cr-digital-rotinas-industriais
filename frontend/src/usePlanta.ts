import { useSearchParams } from 'react-router'
import type { Planta } from './api/tipos'
import { useConsulta } from './api/useConsulta'

/** Planta escolhida no endereço; se não existir, vale a primeira. */
export function usePlanta() {
  const plantas = useConsulta<Planta[]>('/api/plantas')
  const [parametros, setParametros] = useSearchParams()
  const pedida = parametros.get('planta')
  const existe = plantas.dados?.some((p) => String(p.id) === pedida)
  const escolhida = pedida && existe ? pedida : String(plantas.dados?.[0]?.id ?? '')

  return { plantas, escolhida, escolher: (id: string) => setParametros({ planta: id }) }
}

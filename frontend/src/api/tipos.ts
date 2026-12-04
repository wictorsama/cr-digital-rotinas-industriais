export type Cor = 'VERDE' | 'AMARELO' | 'VERMELHO'

export interface Planta {
  id: number
  nome: string
  codigo: string
  ativa: boolean
}

export interface Kpi {
  medicao_id: number
  indicador_id: number
  nome: string
  unidade: string
  real: number
  acumulado: number
  override_valor: number | null
  valor_efetivo: number
  meta: number
  tipo_periodo: string
  origem: string
  semaforo: Cor
}

export interface Snapshot {
  id: number
  planta_id: number
  periodo: string
  delay: number
  speed_loss: number
  waste: number
  oee: number
  tendencia: string
  recalculado: boolean
  total_medicoes: number
  kpis: Kpi[]
}

export interface Dashboard {
  planta: { id: number; nome: string; codigo: string }
  saude_operacional: string | null
  snapshots: Snapshot[]
}

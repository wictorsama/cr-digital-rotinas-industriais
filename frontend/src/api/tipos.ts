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

export interface Pagina<T> {
  total: number
  limit: number
  offset: number
  tem_mais: boolean
  itens: T[]
}

export interface Reuniao {
  id: number
  planta_id: number
  planta_nome: string
  nivel: string
  data_reuniao: string
  dia_semana: string
  inicio: string
  fim: string
  status: string
  campo_timer_segundos: number
  resumo_texto: string
  total_participantes: number
  total_presentes: number
  total_piaps: number
  total_planos_abertos: number
  status_tempo: string
}

export interface Pessoa {
  id: number
  nome: string | null
  cargo: string | null
}

export interface Comentario {
  id: number
  autor: string
  texto: string
  criado_em: string
}

export interface Participante {
  pessoa_id: number
  nome: string
  email: string | null
  cargo: string | null
  presente: boolean
  papel: string
}

export interface Pilar {
  pilar_id: number
  descricao: string
  ordem: number
  timer_segundos: number
  observacao: string
}

export interface IndicadorDaReuniao {
  id: number
  indicador_id: number
  nome: string
  unidade: string
  periodo: string
  real: number
  acumulado: number
  override_valor: number | null
  valor_efetivo: number
  origem: string
  semaforo: Cor
  meta: number
}

export interface Plano {
  id: number
  dono: Pessoa | null
  descricao: string
  prazo: string
  status: string
  semaforo: string
  concluido: boolean
  comentarios: { texto: string; criado_em: string }[]
}

export interface PiapDaReuniao {
  id: number
  criado_por_id: number | null
  criado_por: Pessoa | null
  problema: string
  impacto: string
  acao_imediata: string
  top3: boolean
  go_and_see: boolean
  suporte_solicitado: boolean
  status: string
  criado_em: string
  escalonamentos: { id: number; nivel_origem: string; nivel_destino: string; motivo: string }[]
}

export interface Resumo {
  reuniao: {
    id: number
    planta_id: number
    planta: { nome: string; codigo: string | null } | null
    nivel: string
    data_reuniao: string
    dia_semana: string
    inicio: string
    fim: string
    status: string
    campo_timer_segundos: number
    resumo_texto: string
  }
  tempo_total_pilares_segundos: number
  participantes: Participante[]
  pilares: Pilar[]
  indicadores: IndicadorDaReuniao[]
  planos_acao: Plano[]
  piaps: PiapDaReuniao[]
  comentarios: Comentario[]
}

export interface Escalonado {
  id: number
  nivel_origem: string
  nivel_destino: string
  campo_escalonado_id: number | null
  motivo: string
  criado_em: string
}

export interface Piap {
  id: number
  planta_id: number
  reuniao_id: number
  criado_por: Pessoa | null
  problema: string
  impacto: string
  acao_imediata: string
  top3: boolean
  go_and_see: boolean
  suporte_solicitado: boolean
  status: string
  criado_em: string
  escalonamentos: Escalonado[]
  comentarios: Comentario[]
  prioridade: string
}

export interface Elo {
  id: number
  nivel_origem: string
  nivel_destino: string
}

export interface Escalonamento extends Escalonado {
  piap_id: number
  escalonamento_anterior: Elo | null
  piap_resumo: { problema: string | null; status: string | null; planta_id: number } | null
  cadeia_anterior: Elo[]
  tipo_movimento: string
}

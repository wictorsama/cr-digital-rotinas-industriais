import type { Cor } from './api/tipos'

export const SAUDE: Record<string, { cor: Cor; texto: string }> = {
  ESTAVEL_N1: { cor: 'VERDE', texto: 'Estável (N1)' },
  OBSERVACAO_N2: { cor: 'AMARELO', texto: 'Observação (N2)' },
  ATENCAO_REVISAR_N3: { cor: 'AMARELO', texto: 'Atenção: revisar no N3' },
  CRITICO_ESCALONAR_N4: { cor: 'VERMELHO', texto: 'Crítico: escalonar ao N4' },
}

export const nomeCurto = (nome: string) => nome.replace(/^(Unidade Industrial|Planta) /, '')

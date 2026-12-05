import type { Cor } from '../api/tipos'
import { rotular } from '../formato'
import { Semaforo } from './Semaforo'

const SITUACOES: Record<string, { cor: Cor; texto: string }> = {
  NO_PRAZO: { cor: 'VERDE', texto: 'No prazo' },
  ACIMA_DO_PREVISTO: { cor: 'AMARELO', texto: 'Acima do previsto' },
  ESTOURO_CRITICO: { cor: 'VERMELHO', texto: 'Estouro crítico' },
  MUITO_CURTA: { cor: 'AMARELO', texto: 'Muito curta' },
}

export function SituacaoTempo({ codigo }: { codigo: string }) {
  const situacao = SITUACOES[codigo]
  return situacao ? <Semaforo cor={situacao.cor} rotulo={situacao.texto} /> : <span>{rotular(codigo)}</span>
}

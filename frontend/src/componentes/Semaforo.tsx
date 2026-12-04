import { CircleAlert, CircleCheck, TriangleAlert } from 'lucide-react'
import type { Cor } from '../api/tipos'

const estados = {
  VERDE: { texto: 'Verde', Icone: CircleCheck },
  AMARELO: { texto: 'Amarelo', Icone: TriangleAlert },
  VERMELHO: { texto: 'Vermelho', Icone: CircleAlert },
}

export function Semaforo({ cor, rotulo }: { cor: Cor; rotulo?: string }) {
  const { texto, Icone } = estados[cor] ?? estados.AMARELO
  return (
    <span className={`semaforo semaforo-${cor.toLowerCase()}`}>
      <Icone size={16} aria-hidden="true" />
      <span>{rotulo ?? texto}</span>
    </span>
  )
}

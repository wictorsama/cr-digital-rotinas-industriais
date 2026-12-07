import type { Planta } from '../api/tipos'
import { nomeCurto } from '../saude'

interface Propriedades {
  plantas: Planta[]
  escolhida: string
  aoEscolher: (id: string) => void
}

export function SeletorDePlanta({ plantas, escolhida, aoEscolher }: Propriedades) {
  return (
    <div className="pilulas" role="group" aria-label="Planta">
      {plantas.map((p) => (
        <button key={p.id} type="button" title={p.nome} aria-pressed={String(p.id) === escolhida} onClick={() => aoEscolher(String(p.id))}>
          {nomeCurto(p.nome)}
        </button>
      ))}
    </div>
  )
}

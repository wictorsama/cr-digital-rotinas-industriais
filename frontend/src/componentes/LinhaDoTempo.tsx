import type { Elo } from '../api/tipos'

/** Recebe a cadeia do elo mais próximo ao mais antigo e a desenha na ordem em que aconteceu. */
export function LinhaDoTempo({ atual, anteriores }: { atual: Elo; anteriores: Elo[] }) {
  const passos = [...anteriores].reverse().concat(atual)
  return (
    <ol className="linha-do-tempo">
      {passos.map((p) => (
        <li key={p.id} aria-current={p.id === atual.id ? 'step' : undefined}>{p.nivel_origem} → {p.nivel_destino}</li>
      ))}
    </ol>
  )
}

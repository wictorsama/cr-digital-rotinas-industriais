import { useSyncExternalStore } from 'react'

const CONSULTA = '(max-width: 699px)'

function assinar(avisar: () => void) {
  const midia = window.matchMedia?.(CONSULTA)
  midia?.addEventListener('change', avisar)
  return () => midia?.removeEventListener('change', avisar)
}

/** Verdadeiro em telas do tamanho de um celular. */
export const useEstreito = () => useSyncExternalStore(assinar, () => window.matchMedia?.(CONSULTA).matches ?? false)

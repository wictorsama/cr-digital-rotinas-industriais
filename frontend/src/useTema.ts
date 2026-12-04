import { useEffect, useState } from 'react'

const CHAVE = 'tema'

function temaInicial() {
  const salvo = localStorage.getItem(CHAVE)
  if (salvo) return salvo === 'escuro'
  return window.matchMedia?.('(prefers-color-scheme: dark)').matches ?? false
}

export function useTema() {
  const [escuro, setEscuro] = useState(temaInicial)

  useEffect(() => {
    document.documentElement.dataset.tema = escuro ? 'escuro' : 'claro'
  }, [escuro])

  const alternar = () => {
    localStorage.setItem(CHAVE, escuro ? 'claro' : 'escuro')
    setEscuro(!escuro)
  }

  return { escuro, alternar }
}

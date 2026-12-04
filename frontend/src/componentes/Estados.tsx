import type { ReactNode } from 'react'

interface Propriedades {
  carregando: boolean
  erro: string | null
  vazio?: boolean
  textoVazio?: string
  aoTentar: () => void
  children: () => ReactNode
}

export function Estados({ carregando, erro, vazio, textoVazio, aoTentar, children }: Propriedades) {
  if (carregando) return <p className="estado" role="status">Carregando…</p>
  if (erro) {
    return (
      <div className="estado estado-erro" role="alert">
        <p>{erro}</p>
        <button type="button" className="botao" onClick={aoTentar}>Tentar novamente</button>
      </div>
    )
  }
  if (vazio) return <p className="estado">{textoVazio ?? 'Nada para mostrar.'}</p>
  return <>{children()}</>
}

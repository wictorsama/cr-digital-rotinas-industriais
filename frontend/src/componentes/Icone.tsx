import type { ReactNode } from 'react'

// Grade 24, formas cheias e centradas: camada "apoio" atrás, camada principal na frente.
const ICONES = {
  painel: { claro: '#8ef0ff', escuro: '#2563eb', desenho: <>
    <rect x="3.5" y="3.5" width="7.5" height="10" rx="2.4" />
    <rect className="apoio" x="13" y="3.5" width="7.5" height="6" rx="2.2" />
    <rect x="13" y="11.5" width="7.5" height="9" rx="2.4" />
    <rect className="apoio" x="3.5" y="15.5" width="7.5" height="5" rx="2.2" />
  </> },
  fabrica: { claro: '#7cf3d6', escuro: '#0b8f83', desenho: <>
    <path className="apoio" d="M3 18.75V9.05l6 3.4v-3.4l6 3.4v-8.7h4.4L21 18.75a1.5 1.5 0 0 1-1.5 1.5h-15A1.5 1.5 0 0 1 3 18.75Z" />
    <path d="M6.3 14.5h2.6v2.6H6.3ZM10.7 14.5h2.6v2.6h-2.6ZM15.1 14.5h2.6v2.6h-2.6Z" />
  </> },
  reuniao: { claro: '#c4b5fd', escuro: '#6d28d9', desenho: <>
    <circle className="apoio" cx="4.9" cy="10" r="2.4" />
    <circle className="apoio" cx="19.1" cy="10" r="2.4" />
    <path className="apoio" d="M2 18c0-2.6 1.3-4.3 3.2-4.3 1 0 1.8.4 2.3 1.1C6.2 16 5.6 17.2 5.4 18ZM22 18c0-2.6-1.3-4.3-3.2-4.3-1 0-1.8.4-2.3 1.1 1.3 1.2 1.9 2.4 2.1 3.2Z" />
    <circle cx="12" cy="7.6" r="3.9" />
    <path d="M5.6 20.3c0-4 2.8-6.8 6.4-6.8s6.4 2.8 6.4 6.8Z" />
  </> },
  piap: { claro: '#ffd27a', escuro: '#ea580c', desenho: <g transform="translate(0 .71)">
    <path className="apoio" d="M10.2 3.4a2.1 2.1 0 0 1 3.6 0L21.7 17a2.1 2.1 0 0 1-1.8 3.2H4.1A2.1 2.1 0 0 1 2.3 17Z" />
    <rect x="10.7" y="7.6" width="2.6" height="6.6" rx="1.3" />
    <circle className="mov-pisca" cx="12" cy="16.8" r="1.55" />
  </g> },
  escala: { claro: '#e2ff8a', escuro: '#4d9a12', desenho: <g transform="translate(-.58 0)">
    <rect className="apoio" x="3" y="14" width="4.8" height="7" rx="1.6" />
    <rect className="apoio" x="9.6" y="9.5" width="4.8" height="11.5" rx="1.6" />
    <g className="mov-sobe">
      <path d="M18.6 3 22 7.2a.6.6 0 0 1-.5 1h-5.8a.6.6 0 0 1-.5-1Z" />
      <rect x="16.2" y="9.8" width="4.8" height="11.2" rx="1.6" />
    </g>
  </g> },
  oee: { claro: '#8dffb0', escuro: '#0f9f5a', desenho: <g transform="translate(0 -.5)">
    <path className="apoio" d="M2.5 15a9.5 9.5 0 0 1 19 0h-4a5.5 5.5 0 0 0-11 0Z" />
    <path className="traco-icone mov-agulha" d="M12 15V9.5" />
    <circle cx="12" cy="15" r="2.1" />
    <rect x="5" y="17.3" width="14" height="2.2" rx="1.1" />
  </g> },
  delay: { claro: '#9cc8ff', escuro: '#3346c9', desenho: <>
    <circle className="apoio" cx="12" cy="12" r="9.5" />
    <path className="traco-icone mov-ponteiro" d="M12 12V6.5" />
    <path className="traco-icone" d="M12 12h3.8" />
    <circle cx="12" cy="12" r="1.7" />
  </> },
  speed: { claro: '#f0a6ff', escuro: '#a21caf', desenho: <g transform="translate(-.27 0)">
    <path className="apoio" d="M3 7.1c0-1 1.1-1.6 1.9-1l6.8 4.9a1.2 1.2 0 0 1 0 2l-6.8 4.9c-.8.6-1.9 0-1.9-1Z" />
    <path className="mov-corre" d="M12.3 7.1c0-1 1.1-1.6 1.9-1L21 11a1.2 1.2 0 0 1 0 2l-6.8 4.9c-.8.6-1.9 0-1.9-1Z" />
  </g> },
  waste: { claro: '#ffa3a3', escuro: '#d6264f', desenho: <>
    <path d="M9 3.8c0-.5.4-.8.9-.8h4.2c.5 0 .9.3.9.8V5h4.2a1.2 1.2 0 0 1 0 2.4H4.8a1.2 1.2 0 0 1 0-2.4H9Z" />
    <path className="apoio" d="M5.8 9h12.4l-.9 10.2a2 2 0 0 1-2 1.8H8.7a2 2 0 0 1-2-1.8Z" />
    <path className="traco-icone" d="M10 12.5v5M14 12.5v5" />
  </> },
  plano: { claro: '#8ff0f0', escuro: '#0e7490', desenho: <>
    <rect className="apoio" x="4.5" y="4.5" width="15" height="16.5" rx="3.2" />
    <rect x="8.5" y="3" width="7" height="4" rx="1.6" />
    <path className="traco-icone" d="m8.6 13.8 2.4 2.4 4.5-4.8" />
  </> },
} satisfies Record<string, { claro: string; escuro: string; desenho: ReactNode }>

export type NomeDoIcone = keyof typeof ICONES

export function Icone({ nome }: { nome: NomeDoIcone }) {
  const { claro, escuro, desenho } = ICONES[nome]
  return (
    <span className="icone" style={{ background: `linear-gradient(145deg, ${claro}, ${escuro})`, color: escuro }} aria-hidden="true">
      <svg viewBox="0 0 24 24">{desenho}</svg>
    </span>
  )
}

import { type KeyboardEvent, useEffect, useState } from 'react'
import { buscar } from '../api/cliente'
import type { Cor, Dashboard, Planta } from '../api/tipos'
import { formatarNumero } from '../formato'
import { nomeCurto, SAUDE } from '../saude'
import { useEstreito } from '../useEstreito'

interface Situacao {
  oee: number
  saude: string
}

const CORES: Record<Cor, string> = { VERDE: '#5ee68a', AMARELO: '#ffb23e', VERMELHO: '#ff6459' }
const SEM_DADOS = '#8b9a94'

/** Último dia de cada unidade. `undefined` ainda está carregando; `null` não tem dados. */
function useSituacoes(ids: string) {
  const [situacoes, setSituacoes] = useState<Record<string, Situacao | null>>({})

  useEffect(() => {
    const controle = new AbortController()
    const guardar = (id: string, situacao: Situacao | null) => {
      if (!controle.signal.aborted) setSituacoes((atuais) => ({ ...atuais, [id]: situacao }))
    }
    for (const id of ids.split(',').filter(Boolean)) {
      buscar<Dashboard>(`/api/dashboard/${id}?dias=1`, controle.signal).then(
        (d) => {
          const ultimo = d.snapshots[0]
          guardar(id, ultimo && d.saude_operacional ? { oee: ultimo.oee, saude: d.saude_operacional } : null)
        },
        () => guardar(id, null),
      )
    }
    return () => controle.abort()
  }, [ids])

  return situacoes
}

function Fabrica({ l, cor, alerta }: { l: number; cor: string; alerta: boolean }) {
  return (
    <g transform={`translate(${-l * 0.2} ${l * 0.06}) scale(${l / 62})`}>
      <path d="M-22 0v-22l12 8v-8l12 8v-8l12 8v-24h7l2 38Z" fill="#e8f6f0" fillOpacity=".9" />
      <path d="M-17-6h5v4h-5ZM-6-6h5v4h-5ZM5-6h5v4h-5Z" fill={cor} />
      {alerta && [0, 1, 2].map((k) => (
        <circle key={k} className="fumaca" style={{ animationDelay: `${-k * 1.1}s` }} cx="18" cy="-42" r="4" fill="#fff" />
      ))}
    </g>
  )
}

interface Propriedades {
  plantas: Planta[]
  escolhida: string
  aoEscolher: (id: string) => void
}

export function MapaUnidades({ plantas, escolhida, aoEscolher }: Propriedades) {
  const situacoes = useSituacoes(plantas.map((p) => p.id).join(','))
  const estreito = useEstreito()

  const colunas = estreito ? 3 : 4
  const linhas = Math.max(1, Math.ceil(plantas.length / colunas))
  const largura = estreito ? 390 : 820
  const altura = estreito ? 170 + (linhas - 1) * 117 + 108 : 190 + (linhas - 1) * 125 + 107
  const l = estreito ? 44 : 62
  const meio = l / 2
  const base = l * 0.3
  const centro = { x: largura / 2, y: estreito ? 52 : 62 }

  const unidades = plantas.map((planta, i) => {
    const coluna = i % colunas
    const linha = Math.floor(i / colunas)
    const x = estreito ? 68 + coluna * 127 : 112 + coluna * 198 + (linha % 3 === 1 ? 24 : linha % 3 === 2 ? -8 : 0)
    const y = estreito ? 170 + linha * 117 + (coluna === 1 ? 18 : 0) : 190 + linha * 125 + (coluna % 2 ? 22 : 0)
    const id = String(planta.id)
    const situacao = situacoes[id]
    const saude = situacao ? SAUDE[situacao.saude] : undefined
    const nome = nomeCurto(planta.nome)
    const descricao = situacao
      ? `${nome}: OEE ${formatarNumero(situacao.oee)}%, ${saude?.texto ?? situacao.saude}`
      : `${nome}: ${situacao === undefined ? 'carregando' : 'sem dados'}`
    return {
      id, x, y, nome, descricao, situacao,
      cor: saude ? CORES[saude.cor] : SEM_DADOS,
      alerta: saude !== undefined && saude.cor !== 'VERDE',
      sobe: situacao?.saude === 'CRITICO_ESCALONAR_N4',
    }
  })

  const teclar = (evento: KeyboardEvent, id: string) => {
    if (evento.key !== 'Enter' && evento.key !== ' ') return
    evento.preventDefault()
    aoEscolher(id)
  }

  return (
    <svg className="mapa" viewBox={`0 0 ${largura} ${altura}`} role="group" aria-label="Mapa das unidades">
      {unidades.filter((u) => u.sobe).map((u) => (
        <path
          key={u.id} data-testid="fluxo" className="fluxo" stroke={u.cor} strokeWidth={u.id === escolhida ? 3.4 : 2}
          opacity={u.id === escolhida ? 1 : 0.5}
          d={`M${u.x} ${u.y - 14} C${u.x} ${u.y - 96} ${centro.x} ${centro.y + 104} ${centro.x} ${centro.y + 30}`}
        />
      ))}
      <g transform={`translate(${centro.x} ${centro.y})`} aria-hidden="true">
        <circle className="orbita" r="40" fill="none" stroke="#c8f53c" strokeOpacity=".6" strokeDasharray="3 9" />
        <circle r="29" fill="#0c1512" stroke="#c8f53c" strokeWidth="1.6" />
        <text textAnchor="middle" y="6" fill="#c8f53c" fontSize="17" fontWeight="700">N4</text>
      </g>
      {unidades.map((u) => (
        <g key={u.id} transform={`translate(${u.x} ${u.y})`}>
          <g
            className="unidade" role="button" tabIndex={0} aria-label={u.descricao} aria-pressed={u.id === escolhida}
            onClick={() => aoEscolher(u.id)} onKeyDown={(e) => teclar(e, u.id)}
          >
            {/* Área de toque fixa: o bloco sobe sem fugir do ponteiro. */}
            <rect x={-l} y={-l * 0.85} width={l * 2} height={l * 0.85 + meio + base + 36} fill="transparent" />
            <g className="bloco">
              <ellipse cy={meio + base - 4} rx={l * 1.05} ry={meio * 0.8} fill="#000" opacity=".34" />
              <path d={`M${-l} 0 0 ${meio}v${base}L${-l} ${base}Z`} fill="#ffffff26" />
              <path d={`M0 ${meio} ${l} 0v${base}L0 ${meio + base}Z`} fill="#ffffff14" />
              <path className="tampa" d={`M${-l} 0 0 ${-meio} ${l} 0 0 ${meio}Z`} stroke={u.cor} />
              <Fabrica l={l} cor={u.cor} alerta={u.alerta} />
              {u.alerta && <circle className="halo" cx={l * 0.42} r={l * 0.12} fill={u.cor} />}
              <circle cx={l * 0.42} r={l * 0.1} fill={u.cor} />
              <text className="nome-unidade" y={meio + base + 17}>{u.nome}</text>
              <text className="oee-unidade" y={meio + base + 32} fill={u.cor}>
                {u.situacao ? `${formatarNumero(u.situacao.oee)}% OEE` : '—'}
              </text>
            </g>
          </g>
        </g>
      ))}
    </svg>
  )
}

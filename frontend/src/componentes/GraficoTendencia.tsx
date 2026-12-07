import { useId, useState } from 'react'
import { comUnidade, formatarData, formatarNumero } from '../formato'

export interface Ponto {
  periodo: string
  valor: number
}

const LARGURA = 320
const ALTURA = 120
const MARGEM = { topo: 8, direita: 8, base: 8, esquerda: 40 }

export function GraficoTendencia({ titulo, unidade, pontos }: { titulo: string; unidade: string; pontos: Ponto[] }) {
  const hachura = useId()
  const [emTabela, setEmTabela] = useState(false)
  const [destaque, setDestaque] = useState<number | null>(null)

  const valores = pontos.map((p) => p.valor)
  const minimo = Math.min(...valores)
  const maximo = Math.max(...valores)
  const folga = (maximo - minimo) * 0.1 || 1
  const [base, topo] = [minimo - folga, maximo + folga]

  const larguraUtil = LARGURA - MARGEM.esquerda - MARGEM.direita
  const alturaUtil = ALTURA - MARGEM.topo - MARGEM.base
  const x = (i: number) => MARGEM.esquerda + (pontos.length === 1 ? larguraUtil / 2 : (i * larguraUtil) / (pontos.length - 1))
  const y = (v: number) => MARGEM.topo + alturaUtil - ((v - base) / (topo - base)) * alturaUtil

  const apontado = destaque === null ? undefined : pontos[destaque]
  const ultimo = pontos[pontos.length - 1]
  const linha = pontos.map((p, i) => `${x(i)},${y(p.valor)}`).join(' ')

  return (
    <figure className="cartao grafico" aria-label={`Tendência de ${titulo}`}>
      <figcaption>
        <h2>{titulo}</h2>
        <button type="button" className="botao botao-leve" onClick={() => setEmTabela((v) => !v)}>
          {emTabela ? 'Ver gráfico' : 'Ver tabela'}
        </button>
      </figcaption>
      {emTabela ? (
        <div className="rolagem">
          <table>
            <thead><tr><th>Dia</th><th className="numerico">{titulo}</th></tr></thead>
            <tbody>
              {pontos.map((p) => (
                <tr key={p.periodo}><td>{formatarData(p.periodo)}</td><td className="numerico">{comUnidade(p.valor, unidade)}</td></tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : (
        <>
          <svg viewBox={`0 0 ${LARGURA} ${ALTURA}`} role="img" aria-label={`${titulo} por dia`} onMouseLeave={() => setDestaque(null)}>
            {[maximo, minimo].map((v, i) => (
              <g key={i}>
                <line className="grade" x1={MARGEM.esquerda} x2={LARGURA - MARGEM.direita} y1={y(v)} y2={y(v)} />
                <text className="eixo" x={MARGEM.esquerda - 6} y={y(v) + 3} textAnchor="end">{formatarNumero(v)}</text>
              </g>
            ))}
            <defs>
              <pattern id={hachura} width="8" height="8" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
                <rect className="hachura" width="3" height="8" />
              </pattern>
            </defs>
            <polygon className="area" fill={`url(#${hachura})`} points={`${x(0)},${ALTURA - MARGEM.base} ${linha} ${x(pontos.length - 1)},${ALTURA - MARGEM.base}`} />
            <polyline className="linha" pathLength={1} points={linha} />
            {pontos.map((p, i) => (
              <g key={p.periodo} onMouseEnter={() => setDestaque(i)}>
                <circle data-testid="ponto" className="ponto" cx={x(i)} cy={y(p.valor)} r={destaque === i ? 5 : 3} />
                {/* Área de toque maior que a marca. */}
                <rect className="alvo" x={x(i) - larguraUtil / pontos.length / 2} y={0} width={larguraUtil / pontos.length} height={ALTURA} />
              </g>
            ))}
          </svg>
          <p className="secundario dica" aria-live="polite">
            {apontado
              ? `${formatarData(apontado.periodo)}: ${comUnidade(apontado.valor, unidade)}`
              : ultimo && `${formatarData(pontos[0].periodo)} a ${formatarData(ultimo.periodo)}`}
          </p>
        </>
      )}
    </figure>
  )
}

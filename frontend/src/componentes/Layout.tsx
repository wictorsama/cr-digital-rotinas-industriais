import type { PointerEvent, ReactNode } from 'react'
import { NavLink } from 'react-router'
import { Icone, type NomeDoIcone } from './Icone'

const itens: { para: string; texto: string; curto?: string; icone: NomeDoIcone }[] = [
  { para: '/', texto: 'Painel', icone: 'painel' },
  { para: '/fabrica', texto: 'Fábrica', icone: 'fabrica' },
  { para: '/reunioes', texto: 'Reuniões', icone: 'reuniao' },
  { para: '/piaps', texto: 'PIAPS', icone: 'piap' },
  { para: '/escalonamentos', texto: 'Escalonamentos', curto: 'Escalas', icone: 'escala' },
]

// Reflexo no vidro, acompanhando o ponteiro.
function iluminar(evento: PointerEvent) {
  const cartao = (evento.target as Element).closest<HTMLElement>('.cartao')
  if (!cartao) return
  const caixa = cartao.getBoundingClientRect()
  cartao.style.setProperty('--mx', `${evento.clientX - caixa.left}px`)
  cartao.style.setProperty('--my', `${evento.clientY - caixa.top}px`)
}

export function Layout({ children }: { children: ReactNode }) {
  return (
    <div className="estrutura" onPointerMove={iluminar}>
      <div className="cena" aria-hidden="true">
        <i className="aurora aurora-1" />
        <i className="aurora aurora-2" />
        <i className="aurora aurora-3" />
        <i className="piso" />
      </div>
      <aside className="lateral">
        <p className="marca"><Icone nome="fabrica" /><span>CR Digital</span></p>
        <nav aria-label="Principal">
          {itens.map(({ para, texto, curto, icone }) => (
            <NavLink key={para} to={para} end={para === '/'} aria-label={texto} title={texto}>
              <Icone nome={icone} />
              <span className="rotulo">{texto}</span>
              <span className="rotulo-curto">{curto ?? texto}</span>
            </NavLink>
          ))}
        </nav>
      </aside>
      <main>{children}</main>
    </div>
  )
}

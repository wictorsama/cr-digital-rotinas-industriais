import { Activity, ArrowUpFromLine, ClipboardList, LayoutDashboard, Moon, Sun, Users } from 'lucide-react'
import type { ReactNode } from 'react'
import { NavLink } from 'react-router'
import { useTema } from '../useTema'

const itens = [
  { para: '/', texto: 'Painel', Icone: LayoutDashboard },
  { para: '/reunioes', texto: 'Reuniões', Icone: Users },
  { para: '/piaps', texto: 'PIAPS', Icone: ClipboardList },
  { para: '/escalonamentos', texto: 'Escalonamentos', Icone: ArrowUpFromLine },
]

export function Layout({ children }: { children: ReactNode }) {
  const { escuro, alternar } = useTema()
  return (
    <div className="estrutura">
      <aside className="lateral">
        <p className="marca"><Activity size={22} aria-hidden="true" /><span>CR Digital</span></p>
        <nav aria-label="Principal">
          {itens.map(({ para, texto, Icone }) => (
            <NavLink key={para} to={para} end={para === '/'}>
              <Icone size={20} aria-hidden="true" />
              <span>{texto}</span>
            </NavLink>
          ))}
        </nav>
        <button type="button" className="botao botao-leve tema" onClick={alternar}>
          {escuro ? <Sun size={18} aria-hidden="true" /> : <Moon size={18} aria-hidden="true" />}
          <span>{escuro ? 'Modo claro' : 'Modo escuro'}</span>
        </button>
      </aside>
      <main>{children}</main>
    </div>
  )
}

import { ChevronLeft, ChevronRight } from 'lucide-react'
import { TAMANHO_PAGINA } from '../useFiltros'

interface Propriedades {
  offset: number
  quantidade: number
  temMais: boolean
  aoMudar: (offset: number) => void
}

export function Paginacao({ offset, quantidade, temMais, aoMudar }: Propriedades) {
  return (
    <nav className="paginacao" aria-label="Paginação">
      <span className="secundario">{quantidade ? `Itens ${offset + 1} a ${offset + quantidade}` : ''}</span>
      <button type="button" className="botao botao-leve" disabled={offset === 0} onClick={() => aoMudar(Math.max(0, offset - TAMANHO_PAGINA))}>
        <ChevronLeft size={16} aria-hidden="true" /> Anterior
      </button>
      <button type="button" className="botao botao-leve" disabled={!temMais} onClick={() => aoMudar(offset + TAMANHO_PAGINA)}>
        Próxima <ChevronRight size={16} aria-hidden="true" />
      </button>
    </nav>
  )
}

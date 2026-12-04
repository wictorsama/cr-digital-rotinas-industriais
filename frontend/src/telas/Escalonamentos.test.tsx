import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Escalonamento } from '../api/tipos'
import { resposta, simularApi } from '../testes/api'
import { Escalonamentos } from './Escalonamentos'

const topo: Escalonamento = {
  id: 4, piap_id: 1, nivel_origem: 'N4', nivel_destino: 'N5', campo_escalonado_id: 3, motivo: 'Sem solução na planta',
  criado_em: '2026-03-10 15:00:00', tipo_movimento: 'ESCALONAMENTO_DIRETO',
  escalonamento_anterior: { id: 3, nivel_origem: 'N3', nivel_destino: 'N4' },
  // Do mais próximo ao mais antigo, como a API devolve.
  cadeia_anterior: [
    { id: 3, nivel_origem: 'N3', nivel_destino: 'N4' },
    { id: 2, nivel_origem: 'N2', nivel_destino: 'N3' },
    { id: 1, nivel_origem: 'N1', nivel_destino: 'N2' },
  ],
  piap_resumo: { problema: 'Parada na envasadora', status: 'ABERTO', planta_id: 1 },
}

const orfao: Escalonamento = {
  ...topo, id: 9, nivel_origem: 'N1', nivel_destino: 'N3', campo_escalonado_id: null, escalonamento_anterior: null,
  cadeia_anterior: [], piap_resumo: null, tipo_movimento: 'ESCALONAMENTO_ACELERADO', motivo: '',
}

function abrir(itens: Escalonamento[] = [topo, orfao]) {
  const chamadas = simularApi(() => resposta({ total: itens.length, limit: 12, offset: 0, tem_mais: false, itens }))
  render(<MemoryRouter initialEntries={['/escalonamentos']}><Escalonamentos /></MemoryRouter>)
  return () => new URL(chamadas.at(-1)!, 'http://x')
}

const cartao = (nome: string) => screen.findByRole('article', { name: nome })

describe('Escalonamentos', () => {
  it('ordena a linha do tempo do nível mais baixo ao atual', async () => {
    abrir()
    const passos = within(await cartao('Escalonamento #4')).getAllByRole('listitem')

    expect(passos.map((p) => p.textContent)).toEqual(['N1 → N2', 'N2 → N3', 'N3 → N4', 'N4 → N5'])
    expect(passos.at(-1)).toHaveAttribute('aria-current', 'step')
  })

  it('mostra um único passo e N/A quando não há cadeia nem PIAP', async () => {
    abrir()
    const c = within(await cartao('Escalonamento #9'))

    expect(c.getAllByRole('listitem')).toHaveLength(1)
    expect(c.getByText('PIAP N/A', { exact: false })).toBeInTheDocument()
    expect(c.getByText('Motivo não informado.')).toBeInTheDocument()
  })

  it('filtra por nível de origem e de destino', async () => {
    const ultima = abrir()
    await cartao('Escalonamento #4')

    await userEvent.selectOptions(screen.getByLabelText('Origem'), 'N4')
    await userEvent.selectOptions(screen.getByLabelText('Destino'), 'N5')
    await cartao('Escalonamento #4')

    expect(ultima().pathname).toBe('/api/escalonamentos')
    expect(ultima().searchParams.get('nivelOrigem')).toBe('N4')
    expect(ultima().searchParams.get('nivelDestino')).toBe('N5')
    expect(ultima().searchParams.get('offset')).toBe('0')
  })

  it('informa quando o filtro não encontra escalonamentos', async () => {
    abrir([])
    expect(await screen.findByText('Nenhum escalonamento para estes filtros.')).toBeInTheDocument()
  })
})

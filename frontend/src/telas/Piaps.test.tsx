import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Piap } from '../api/tipos'
import { resposta, simularApi } from '../testes/api'
import { Piaps } from './Piaps'

const completo: Piap = {
  id: 1, planta_id: 1, reuniao_id: 7, criado_por: { id: 3, nome: 'Ana Souza', cargo: 'Supervisão' },
  problema: 'Parada na envasadora', impacto: 'Parada de linha', acao_imediata: 'Isolar', top3: true, go_and_see: true,
  suporte_solicitado: true, status: 'ABERTO', criado_em: '2026-03-10 08:15:00', prioridade: 'P0_IMEDIATA',
  escalonamentos: [{ id: 5, nivel_origem: 'N1', nivel_destino: 'N2', campo_escalonado_id: null, motivo: 'Sem peça', criado_em: '2026-03-10 09:00:00' }],
  comentarios: [{ id: 8, autor: 'N/A', texto: 'Aguardando peça', criado_em: '2026-03-10 12:00:00' }],
}

const simples: Piap = {
  ...completo, id: 2, problema: 'Vazamento', criado_por: null, top3: false, go_and_see: false, suporte_solicitado: false,
  prioridade: 'P3_ROTINA', escalonamentos: [], comentarios: [],
}

function abrir(endereco = '/piaps', itens: Piap[] = [completo, simples]) {
  const chamadas = simularApi(() => resposta({ total: itens.length, limit: 12, offset: 0, tem_mais: false, itens }))
  render(<MemoryRouter initialEntries={[endereco]}><Piaps /></MemoryRouter>)
  return () => new URL(chamadas.at(-1)!, 'http://x')
}

const cartao = (nome: string) => screen.findByRole('article', { name: nome })

describe('Piaps', () => {
  it('gera a consulta com status e Top 3 e volta à primeira página', async () => {
    const ultima = abrir('/piaps?offset=12')
    await cartao('Parada na envasadora')

    await userEvent.selectOptions(screen.getByLabelText('Status'), 'EM_ANALISE')
    await userEvent.selectOptions(screen.getByLabelText('Top 3'), 'true')
    await cartao('Parada na envasadora')

    expect(ultima().pathname).toBe('/api/piaps')
    expect(ultima().searchParams.get('status')).toBe('EM_ANALISE')
    expect(ultima().searchParams.get('top3')).toBe('true')
    expect(ultima().searchParams.get('offset')).toBe('0')
    expect(ultima().searchParams.get('ordem')).toBe('desc')
  })

  it('mostra marcadores, prioridade, autor, escalonamentos e comentários', async () => {
    abrir()
    const c = within(await cartao('Parada na envasadora'))

    for (const texto of ['Top 3', 'Go and See', 'Suporte solicitado', 'P0 imediata']) expect(c.getByText(texto)).toBeInTheDocument()
    expect(c.getByText('Ana Souza', { exact: false })).toBeInTheDocument()
    expect(c.getByText('N1 → N2', { exact: false })).toBeInTheDocument()
    expect(c.getByText('Aguardando peça')).toBeInTheDocument()
  })

  it('mostra N/A quando não há autor e omite marcadores que não se aplicam', async () => {
    abrir()
    const c = within(await cartao('Vazamento'))

    expect(c.getByText('Autor: N/A', { exact: false })).toBeInTheDocument()
    expect(c.queryByText('Top 3')).toBeNull()
    expect(c.queryByText('Go and See')).toBeNull()
    expect(c.getByText('Sem escalonamentos.')).toBeInTheDocument()
    expect(c.getByText('Sem comentários.')).toBeInTheDocument()
  })

  it('informa quando o filtro não encontra PIAPS', async () => {
    abrir('/piaps', [])
    expect(await screen.findByText('Nenhum PIAP para estes filtros.')).toBeInTheDocument()
  })
})

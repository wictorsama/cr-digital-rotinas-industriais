import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, useLocation } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Reuniao } from '../api/tipos'
import { resposta, simularApi } from '../testes/api'
import { Reunioes } from './Reunioes'

const reuniao: Reuniao = {
  id: 7, planta_id: 1, planta_nome: 'Planta Alfa (PL-01)', nivel: 'N2', data_reuniao: '2026-03-10', dia_semana: 'terça-feira',
  inicio: '2026-03-10 07:00:00', fim: '2026-03-10 07:30:00', status: 'CONCLUIDA', campo_timer_segundos: 1300, resumo_texto: '',
  total_participantes: 4, total_presentes: 3, total_piaps: 2, total_planos_abertos: 1, status_tempo: 'ESTOURO_CRITICO',
}

function Endereco() {
  return <output data-testid="endereco">{useLocation().search}</output>
}

function abrir(endereco = '/reunioes', temMais = false, itens: Reuniao[] = [reuniao]) {
  const chamadas = simularApi((caminho) =>
    caminho === '/api/plantas'
      ? resposta([{ id: 1, nome: 'Planta Alfa', codigo: 'PL-01', ativa: true }, { id: 2, nome: 'Planta Beta', codigo: 'PL-02', ativa: true }])
      : resposta({ total: itens.length, limit: 12, offset: 0, tem_mais: temMais, itens }),
  )
  render(<MemoryRouter initialEntries={[endereco]}><Reunioes /><Endereco /></MemoryRouter>)
  const ultima = () => new URL(chamadas.filter((c) => c.startsWith('/api/reunioes')).at(-1)!, 'http://x').searchParams
  return { ultima }
}

const url = () => new URLSearchParams(screen.getByTestId('endereco').textContent!)

describe('Reunioes', () => {
  it('lista as mais recentes primeiro, com presença, situação do tempo e link para o resumo', async () => {
    const { ultima } = abrir()

    expect(await screen.findByRole('link', { name: '#7' })).toHaveAttribute('href', '/reunioes/7')
    expect(screen.getByText('3 de 4')).toBeInTheDocument()
    expect(screen.getByText('Estouro crítico')).toBeInTheDocument()
    expect(ultima().get('ordem')).toBe('desc')
    expect(ultima().get('offset')).toBe('0')
  })

  it('leva planta, nível e turno para a URL e para a chamada, voltando à primeira página', async () => {
    const { ultima } = abrir('/reunioes?offset=24')
    await screen.findByRole('link', { name: '#7' })
    expect(ultima().get('offset')).toBe('24')

    await userEvent.selectOptions(screen.getByLabelText('Planta'), '2')
    await userEvent.selectOptions(screen.getByLabelText('Nível'), 'N3')
    await userEvent.selectOptions(screen.getByLabelText('Turno'), 'B')
    await screen.findByRole('link', { name: '#7' })

    for (const parametros of [url(), ultima()]) {
      expect(parametros.get('plantaId')).toBe('2')
      expect(parametros.get('nivel')).toBe('N3')
      expect(parametros.get('turno')).toBe('B')
    }
    expect(url().has('offset')).toBe(false)
    expect(ultima().get('offset')).toBe('0')
  })

  it('desabilita "Próxima" quando não há mais itens', async () => {
    abrir()
    await screen.findByRole('link', { name: '#7' })

    expect(screen.getByRole('button', { name: 'Próxima' })).toBeDisabled()
    expect(screen.getByRole('button', { name: 'Anterior' })).toBeDisabled()
  })

  it('avança a página quando há mais itens', async () => {
    const { ultima } = abrir('/reunioes?nivel=N2', true)
    await screen.findByRole('link', { name: '#7' })

    await userEvent.click(screen.getByRole('button', { name: 'Próxima' }))
    await screen.findByRole('link', { name: '#7' })

    expect(ultima().get('offset')).toBe('12')
    expect(ultima().get('nivel')).toBe('N2')
  })

  it('informa quando o filtro não encontra reuniões', async () => {
    abrir('/reunioes', false, [])
    expect(await screen.findByText('Nenhuma reunião para estes filtros.')).toBeInTheDocument()
  })
})

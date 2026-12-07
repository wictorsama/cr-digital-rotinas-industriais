import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import type { Dashboard } from '../api/tipos'
import { resposta, simularApi } from '../testes/api'
import { MapaUnidades } from './MapaUnidades'

const plantas = [
  { id: 1, nome: 'Unidade Industrial Alfa', codigo: 'PL-01', ativa: true },
  { id: 2, nome: 'Unidade Industrial Beta', codigo: 'PL-02', ativa: true },
  { id: 3, nome: 'Unidade Industrial Gama', codigo: 'PL-03', ativa: true },
]

function dashboard(saude: string, oee: number): Dashboard {
  return {
    planta: plantas[0],
    saude_operacional: saude,
    snapshots: [{
      id: 1, planta_id: 1, periodo: '2026-12-31', oee, delay: 1, speed_loss: 1, waste: 1,
      tendencia: 'ESTAVEL', recalculado: false, total_medicoes: 0, kpis: [],
    }],
  }
}

function abrir(aoEscolher = () => {}) {
  const chamadas = simularApi((caminho) => {
    if (caminho.startsWith('/api/dashboard/1')) return resposta(dashboard('CRITICO_ESCALONAR_N4', 59.79))
    if (caminho.startsWith('/api/dashboard/2')) return resposta(dashboard('ESTAVEL_N1', 92))
    return resposta({ erro: 'Banco indisponível' }, 503)
  })
  render(<MapaUnidades plantas={plantas} escolhida="1" aoEscolher={aoEscolher} />)
  return chamadas
}

describe('MapaUnidades', () => {
  it('mostra OEE e situação do último dia de cada unidade', async () => {
    const chamadas = abrir()

    expect(await screen.findByRole('button', { name: 'Alfa: OEE 59,79%, Crítico: escalonar ao N4' })).toHaveAttribute('aria-pressed', 'true')
    expect(await screen.findByRole('button', { name: 'Beta: OEE 92%, Estável (N1)' })).toHaveAttribute('aria-pressed', 'false')
    expect(chamadas).toEqual(['/api/dashboard/1?dias=1', '/api/dashboard/2?dias=1', '/api/dashboard/3?dias=1'])
  })

  it('mantém no mapa a unidade que não respondeu', async () => {
    abrir()

    expect(await screen.findByRole('button', { name: 'Gama: sem dados' })).toBeInTheDocument()
  })

  it('anima uma linha somente para as unidades que pedem o N4', async () => {
    abrir()
    await screen.findByRole('button', { name: /^Beta: OEE/ })
    await screen.findByRole('button', { name: /^Alfa: OEE/ })

    expect(screen.getAllByTestId('fluxo')).toHaveLength(1)
  })

  it('avisa a unidade escolhida por clique e por teclado', async () => {
    const aoEscolher = vi.fn()
    abrir(aoEscolher)

    await userEvent.click(await screen.findByRole('button', { name: /^Beta/ }))
    screen.getByRole('button', { name: /^Gama/ }).focus()
    await userEvent.keyboard('{Enter}')

    expect(aoEscolher.mock.calls).toEqual([['2'], ['3']])
  })
})

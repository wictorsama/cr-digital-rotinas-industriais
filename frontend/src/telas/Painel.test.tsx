import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Dashboard, Kpi, Snapshot } from '../api/tipos'
import { resposta, simularApi } from '../testes/api'
import { Painel } from './Painel'

const plantas = [
  { id: 1, nome: 'Planta Alfa', codigo: 'PL-01', ativa: true },
  { id: 2, nome: 'Planta Beta', codigo: 'PL-02', ativa: true },
]

function kpi(indicador_id: number, nome: string, extra: Partial<Kpi> = {}): Kpi {
  return {
    medicao_id: indicador_id, indicador_id, nome, unidade: '%', real: 1, acumulado: 1.5, override_valor: null,
    valor_efetivo: 1, meta: 5, tipo_periodo: 'DIA', origem: 'TELEMETRIA', semaforo: 'VERDE', ...extra,
  }
}

function snapshot(id: number, periodo: string, oee: number, kpis: Kpi[] = []): Snapshot {
  return {
    id, periodo, oee, planta_id: 1, delay: 1, speed_loss: 2, waste: 3, tendencia: 'ESTAVEL',
    recalculado: false, total_medicoes: kpis.length, kpis,
  }
}

const quatroKpis = [
  kpi(1, 'Delay'),
  kpi(2, 'Speed Loss', { valor_efetivo: 7.13, semaforo: 'AMARELO' }),
  kpi(3, 'Waste', { valor_efetivo: 7.83, semaforo: 'VERMELHO' }),
  kpi(4, 'OEE', { real: 70, valor_efetivo: 81.5, override_valor: 81.5, meta: 85, semaforo: 'AMARELO' }),
]

function dashboard(snapshots: Snapshot[]): Dashboard {
  return { planta: plantas[0], saude_operacional: snapshots.length ? 'OBSERVACAO_N2' : null, snapshots }
}

function abrir(corpo: () => Response | Promise<Response>, endereco = '/') {
  const chamadas = simularApi((caminho) => (caminho === '/api/plantas' ? resposta(plantas) : corpo()))
  render(<MemoryRouter initialEntries={[endereco]}><Painel /></MemoryRouter>)
  return chamadas
}

const cartao = (nome: string) => screen.findByRole('article', { name: nome })
const unidade = (nome: string) => within(screen.getByRole('group', { name: 'Planta' })).getByRole('button', { name: nome })

describe('Painel', () => {
  it('mostra carregando enquanto a API não responde', async () => {
    abrir(() => new Promise<Response>(() => {}))
    await screen.findByRole('group', { name: 'Planta' })
    expect(screen.getByText('Carregando…')).toBeInTheDocument()
  })

  it('mostra o erro e consulta de novo ao tentar novamente', async () => {
    let falhar = true
    abrir(() => (falhar ? resposta({ erro: 'Banco indisponível' }, 503) : resposta(dashboard([]))))
    expect(await screen.findByText('Banco indisponível')).toBeInTheDocument()

    falhar = false
    await userEvent.click(screen.getByRole('button', { name: 'Tentar novamente' }))

    expect(await screen.findByText('Nenhum snapshot para esta planta.')).toBeInTheDocument()
  })

  it('mostra os quatro indicadores com valor efetivo, meta e marca de override', async () => {
    abrir(() => resposta(dashboard([snapshot(1, '2026-03-10', 80, quatroKpis)])))

    const oee = await cartao('OEE')
    expect(within(oee).getByText('81,5%')).toBeInTheDocument()
    expect(within(oee).getByText('Meta 85%')).toBeInTheDocument()
    expect(within(oee).getByText('Override')).toBeInTheDocument()
    expect(within(oee).getByText('Amarelo')).toBeInTheDocument()
    expect(screen.getAllByRole('article')).toHaveLength(4)
    expect(within(await cartao('Delay')).queryByText('Override')).toBeNull()
  })

  it('resume no cartão a evolução diária do indicador', async () => {
    abrir(() => resposta(dashboard([snapshot(2, '2026-03-10', 80, quatroKpis), snapshot(1, '2026-03-09', 90)])))

    const linha = within(await cartao('OEE')).getByTestId('minilinha')

    expect(linha.getAttribute('points')?.split(' ')).toHaveLength(2)
  })

  it('mantém o cartão do indicador sem medição no dia', async () => {
    abrir(() => resposta(dashboard([snapshot(1, '2026-03-10', 80, quatroKpis.slice(0, 3))])))

    expect(within(await cartao('OEE')).getByText('Sem medição no dia')).toBeInTheDocument()
  })

  it('lista em "Precisa de atenção" só os indicadores fora da meta e a saúde da planta', async () => {
    abrir(() => resposta(dashboard([snapshot(1, '2026-03-10', 80, quatroKpis)])))

    const atencao = await screen.findByRole('region', { name: 'Precisa de atenção' })
    expect(within(atencao).getByText('Observação (N2)')).toBeInTheDocument()
    expect(within(atencao).getAllByRole('listitem').map((i) => i.textContent)).toEqual([
      expect.stringContaining('Waste'),
      expect.stringContaining('OEE'),
      expect.stringContaining('Speed Loss'),
    ])
  })

  it('desenha um ponto por dia, o do snapshot de maior id, e oferece tabela', async () => {
    abrir(() => resposta(dashboard([
      snapshot(3, '2026-03-10', 82),
      snapshot(2, '2026-03-10', 80),
      snapshot(1, '2026-03-09', 90),
    ])))

    const grafico = await screen.findByRole('figure', { name: 'Tendência de OEE' })
    expect(within(grafico).getAllByTestId('ponto')).toHaveLength(2)

    await userEvent.click(within(grafico).getByRole('button', { name: 'Ver tabela' }))

    const linhas = within(grafico).getAllByRole('row').slice(1).map((l) => l.textContent)
    expect(linhas).toEqual(['09/03/202690%', '10/03/202682%'])
  })

  it('usa a primeira planta quando o endereço traz uma que não existe', async () => {
    const chamadas = abrir(() => resposta(dashboard([])), '/?planta=999')
    await screen.findByText('Nenhum snapshot para esta planta.')

    expect(unidade('Alfa')).toHaveAttribute('aria-pressed', 'true')
    expect(chamadas).toContain('/api/dashboard/1?dias=30')
    expect(chamadas).not.toContain('/api/dashboard/999?dias=30')
  })

  it('consulta a planta escolhida no seletor', async () => {
    const chamadas = abrir(() => resposta(dashboard([])))
    await screen.findByText('Nenhum snapshot para esta planta.')

    await userEvent.click(unidade('Beta'))

    expect(chamadas).toContain('/api/dashboard/2?dias=30')
  })

  it('mostra as reuniões recentes da planta escolhida', async () => {
    const reuniao = {
      id: 41, planta_id: 1, planta_nome: 'Planta Alfa', nivel: 'N2', data_reuniao: '2026-03-10', dia_semana: 'TER',
      inicio: '', fim: '', status: 'CONCLUIDA', campo_timer_segundos: 900, resumo_texto: '', total_participantes: 8,
      total_presentes: 7, total_piaps: 1, total_planos_abertos: 0, status_tempo: 'NO_PRAZO',
    }
    const chamadas = simularApi((caminho) => {
      if (caminho === '/api/plantas') return resposta(plantas)
      if (caminho.startsWith('/api/reunioes')) return resposta({ total: 1, limit: 3, offset: 0, tem_mais: false, itens: [reuniao] })
      return resposta(dashboard([]))
    })
    render(<MemoryRouter><Painel /></MemoryRouter>)

    const link = await screen.findByRole('link', { name: 'N2 · 10/03/2026' })

    expect(link).toHaveAttribute('href', '/reunioes/41')
    expect(chamadas).toContain('/api/reunioes?plantaId=1&limit=3&ordem=desc')
  })
})

import { render, screen, within } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { Resumo } from '../api/tipos'
import { resposta, simularApi } from '../testes/api'
import { ResumoReuniao } from './ResumoReuniao'

const resumo: Resumo = {
  reuniao: {
    id: 7, planta_id: 1, planta: { nome: 'Planta Alfa', codigo: 'PL-01' }, nivel: 'N2', data_reuniao: '2026-03-10',
    dia_semana: 'terça-feira', inicio: '2026-03-10 07:00:00', fim: '2026-03-10 07:30:00', status: 'CONCLUIDA',
    campo_timer_segundos: 1300, resumo_texto: 'Texto da síntese',
  },
  tempo_total_pilares_segundos: 390,
  participantes: [{ pessoa_id: 3, nome: 'Ana Souza', email: null, cargo: 'Supervisão', presente: false, papel: 'Facilitação' }],
  pilares: [{ pilar_id: 1, descricao: 'Segurança', ordem: 1, timer_segundos: 390, observacao: 'Sem ocorrências' }],
  indicadores: [{
    id: 1, indicador_id: 4, nome: 'OEE', unidade: '%', periodo: '2026-03-10', real: 90, acumulado: 89, override_valor: 80,
    valor_efetivo: 80, origem: 'OVERRIDE_MANUAL', semaforo: 'AMARELO', meta: 85,
  }],
  planos_acao: [{
    id: 1, dono: null, descricao: 'Trocar sensor', prazo: '2026-04-01', status: 'EM_ANDAMENTO', semaforo: 'VERMELHO',
    concluido: false, comentarios: [{ texto: 'Peça pedida', criado_em: '2026-03-11 08:00:00' }],
  }],
  piaps: [{
    id: 9, criado_por_id: 8, criado_por: { id: 8, nome: 'Bruno Lima', cargo: 'Manutenção' }, problema: 'Parada na envasadora', impacto: 'Parada de linha', acao_imediata: 'Isolar', top3: true,
    go_and_see: false, suporte_solicitado: false, status: 'ABERTO', criado_em: '2026-03-10 08:15:00', escalonamentos: [],
  }],
  comentarios: [{ id: 5, autor: 'N/A', texto: 'Comentário geral', criado_em: '2026-03-10 12:00:00' }],
}

const SECOES = ['Dados', 'Presença', 'Tempo por pilar', 'Indicadores', 'Planos de ação', 'PIAPS', 'Comentários']

function abrir(corpo: unknown, status = 200) {
  const chamadas = simularApi(() => resposta(corpo, status))
  render(
    <MemoryRouter initialEntries={['/reunioes/7']}>
      <Routes><Route path="/reunioes/:id" element={<ResumoReuniao />} /></Routes>
    </MemoryRouter>,
  )
  return chamadas
}

const secao = (nome: string) => screen.findByRole('region', { name: nome })

describe('ResumoReuniao', () => {
  it('mostra as sete seções com o conteúdo da reunião', async () => {
    const chamadas = abrir(resumo)

    for (const nome of SECOES) expect(await secao(nome)).toBeInTheDocument()
    expect(chamadas).toEqual(['/api/reunioes/7/resumo'])
    expect(within(await secao('Dados')).getByText('Texto da síntese')).toBeInTheDocument()
    expect(within(await secao('Presença')).getByText('Ausente')).toBeInTheDocument()
    expect(within(await secao('Tempo por pilar')).getAllByText('6 min 30 s').length).toBeGreaterThan(0)
    expect(within(await secao('Indicadores')).getByText('80%')).toBeInTheDocument()
    expect(within(await secao('Indicadores')).getByText('85%')).toBeInTheDocument()
    expect(within(await secao('Indicadores')).getByText('Override')).toBeInTheDocument()
    expect(within(await secao('Planos de ação')).getByText('N/A')).toBeInTheDocument()
    expect(within(await secao('Planos de ação')).getByText('Peça pedida')).toBeInTheDocument()
    expect(within(await secao('PIAPS')).getByText('Bruno Lima', { exact: false })).toBeInTheDocument()
    expect(within(await secao('Comentários')).getByText('Comentário geral')).toBeInTheDocument()
  })

  it('dá texto próprio a cada seção vazia', async () => {
    abrir({
      ...resumo, reuniao: { ...resumo.reuniao, planta: null, resumo_texto: '' }, tempo_total_pilares_segundos: 0,
      participantes: [], pilares: [], indicadores: [], planos_acao: [], piaps: [], comentarios: [],
    })

    for (const texto of [
      'Sem síntese registrada.', 'Nenhum participante registrado.', 'Nenhum pilar cronometrado.',
      'Nenhum indicador nesta reunião.', 'Nenhum plano de ação.', 'Nenhum PIAP registrado nesta reunião.', 'Nenhum comentário.',
    ]) expect(await screen.findByText(texto)).toBeInTheDocument()
  })

  it('mostra a mensagem da API quando a reunião não existe', async () => {
    abrir({ erro: 'Reunião não encontrada' }, 404)
    expect(await screen.findByText('Reunião não encontrada')).toBeInTheDocument()
  })
})

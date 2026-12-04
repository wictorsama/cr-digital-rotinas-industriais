import { act, renderHook, waitFor } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { resposta, simularApi } from '../testes/api'
import { useConsulta } from './useConsulta'

describe('useConsulta', () => {
  it('ignora a resposta do caminho anterior que chega depois', async () => {
    const pendentes = new Map<string, (r: Response) => void>()
    simularApi((caminho) => new Promise<Response>((resolver) => pendentes.set(caminho, resolver)))
    const { result, rerender } = renderHook(({ caminho }) => useConsulta<{ nome: string }>(caminho), {
      initialProps: { caminho: '/api/antiga' },
    })

    rerender({ caminho: '/api/nova' })
    await act(async () => pendentes.get('/api/nova')!(resposta({ nome: 'nova' })))
    await waitFor(() => expect(result.current.dados?.nome).toBe('nova'))
    await act(async () => pendentes.get('/api/antiga')!(resposta({ nome: 'antiga' })))

    expect(result.current.dados?.nome).toBe('nova')
    expect(result.current.carregando).toBe(false)
  })

  it('não mostra dados do caminho anterior enquanto o novo carrega', async () => {
    simularApi((caminho) => (caminho === '/api/a' ? resposta({ nome: 'a' }) : new Promise<Response>(() => {})))
    const { result, rerender } = renderHook(({ caminho }) => useConsulta<{ nome: string }>(caminho), {
      initialProps: { caminho: '/api/a' },
    })
    await waitFor(() => expect(result.current.dados?.nome).toBe('a'))

    rerender({ caminho: '/api/b' })

    expect(result.current.dados).toBeNull()
    expect(result.current.carregando).toBe(true)
  })

  it('expõe a mensagem de erro da API', async () => {
    simularApi(() => resposta({ erro: 'Planta não encontrada' }, 404))
    const { result } = renderHook(() => useConsulta('/api/dashboard/999'))

    await waitFor(() => expect(result.current.erro).toBe('Planta não encontrada'))
  })
})

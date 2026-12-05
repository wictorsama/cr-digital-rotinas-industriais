import { describe, expect, it } from 'vitest'
import { rotular } from './formato'

describe('rotular', () => {
  it.each([['P2_MEDIA', 'P2 média'], ['EM_ANALISE', 'Em análise'], ['EM_ANDAMENTO', 'Em andamento'], ['', '—']])(
    'escreve %s como %s',
    (codigo, texto) => expect(rotular(codigo)).toBe(texto),
  )
})

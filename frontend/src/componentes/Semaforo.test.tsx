import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { Semaforo } from './Semaforo'

describe('Semaforo', () => {
  it.each([['VERDE', 'Verde'], ['AMARELO', 'Amarelo'], ['VERMELHO', 'Vermelho']] as const)(
    'mostra texto e ícone para %s',
    (cor, texto) => {
      const { container } = render(<Semaforo cor={cor} />)
      expect(screen.getByText(texto)).toBeInTheDocument()
      expect(container.querySelector('svg')).not.toBeNull()
    },
  )
})

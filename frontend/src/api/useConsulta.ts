import { useEffect, useState } from 'react'
import { buscar } from './cliente'

interface Resultado<T> {
  chave: string
  dados: T | null
  erro: string | null
}

export function useConsulta<T>(caminho: string) {
  const [tentativa, setTentativa] = useState(0)
  const [resultado, setResultado] = useState<Resultado<T>>()
  const chave = `${tentativa} ${caminho}`

  useEffect(() => {
    const controle = new AbortController()
    const guardar = (dados: T | null, erro: string | null) => {
      if (!controle.signal.aborted) setResultado({ chave, dados, erro })
    }
    buscar<T>(caminho, controle.signal).then(
      (dados) => guardar(dados, null),
      (falha: Error) => guardar(null, falha.message),
    )
    return () => controle.abort()
  }, [caminho, chave])

  // Só vale o resultado do pedido atual; o de um caminho anterior nunca é exibido.
  const atual = resultado?.chave === chave ? resultado : undefined
  return {
    dados: atual?.dados ?? null,
    erro: atual?.erro ?? null,
    carregando: !atual,
    recarregar: () => setTentativa((t) => t + 1),
  }
}

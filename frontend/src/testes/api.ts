import { vi } from 'vitest'

export function resposta(corpo: unknown, status = 200) {
  return new Response(JSON.stringify(corpo), { status, headers: { 'Content-Type': 'application/json' } })
}

// Substitui a rede: cada caminho pedido é resolvido pela função informada.
export function simularApi(responder: (caminho: string) => Response | Promise<Response>) {
  const chamadas: string[] = []
  vi.stubGlobal('fetch', (caminho: string) => {
    chamadas.push(caminho)
    return Promise.resolve(responder(caminho))
  })
  return chamadas
}

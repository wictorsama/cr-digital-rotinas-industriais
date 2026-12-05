export async function buscar<T>(caminho: string, sinal: AbortSignal): Promise<T> {
  let resposta: Response
  try {
    resposta = await fetch(caminho, { signal: sinal })
  } catch {
    throw new Error('Não foi possível falar com a API')
  }

  const corpo: unknown = await resposta.json().catch(() => null)
  if (!resposta.ok) {
    const erro = (corpo as { erro?: string } | null)?.erro
    throw new Error(erro ?? `Falha ao consultar a API (${resposta.status})`)
  }
  if (corpo === null) throw new Error('Resposta inválida da API')
  return corpo as T
}

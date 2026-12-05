import { useSearchParams } from 'react-router'

export const TAMANHO_PAGINA = 12

/** Filtros e página guardados na URL, para que o endereço reproduza a tela. */
export function useFiltros(nomes: string[]) {
  const [parametros, setParametros] = useSearchParams()
  const offset = Math.max(0, Math.trunc(Number(parametros.get('offset'))) || 0)
  const valor = (nome: string) => parametros.get(nome) ?? ''

  // Mudar um filtro volta à primeira página.
  const filtrar = (nome: string, novo: string) =>
    setParametros((atuais) => {
      const proximos = new URLSearchParams(atuais)
      if (novo) proximos.set(nome, novo)
      else proximos.delete(nome)
      proximos.delete('offset')
      return proximos
    })

  const irPara = (novo: number) =>
    setParametros((atuais) => {
      const proximos = new URLSearchParams(atuais)
      if (novo > 0) proximos.set('offset', String(novo))
      else proximos.delete('offset')
      return proximos
    })

  const consulta = new URLSearchParams({ ordem: 'desc', limit: String(TAMANHO_PAGINA), offset: String(offset) })
  for (const nome of nomes) if (valor(nome)) consulta.set(nome, valor(nome))

  return { valor, filtrar, irPara, offset, consulta: consulta.toString() }
}

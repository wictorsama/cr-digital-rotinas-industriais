const numero = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 2 })

export const formatarNumero = (valor: number) => numero.format(valor)

export const comUnidade = (valor: number, unidade: string) =>
  unidade === '%' ? `${formatarNumero(valor)}%` : `${formatarNumero(valor)} ${unidade}`

export const formatarData = (data: string) => data.split('-').reverse().join('/')

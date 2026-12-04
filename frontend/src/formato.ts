const numero = new Intl.NumberFormat('pt-BR', { maximumFractionDigits: 2 })

export const formatarNumero = (valor: number) => numero.format(valor)

export const comUnidade = (valor: number, unidade: string) =>
  unidade === '%' ? `${formatarNumero(valor)}%` : `${formatarNumero(valor)} ${unidade}`

export const formatarData = (data: string) => data.split('-').reverse().join('/')

export const formatarDataHora = (texto: string) => {
  const [data, hora = ''] = texto.split(' ')
  return data ? `${formatarData(data)} ${hora.slice(0, 5)}`.trim() : '—'
}

export function formatarDuracao(segundos: number) {
  const minutos = Math.floor(segundos / 60)
  const resto = segundos % 60
  if (!minutos) return `${resto} s`
  return resto ? `${minutos} min ${resto} s` : `${minutos} min`
}

const PALAVRAS: Record<string, string> = {
  CONCLUIDA: 'Concluída',
  CONCLUIDO: 'Concluído',
  EM_ANALISE: 'Em análise',
  MANUTENCAO: 'Manutenção',
  P2_MEDIA: 'P2 média',
}

/** Transforma um código como EM_ANDAMENTO em "Em andamento". */
export function rotular(codigo: string) {
  if (!codigo) return '—'
  const texto = codigo.replaceAll('_', ' ').toLowerCase()
  return PALAVRAS[codigo] ?? texto.charAt(0).toUpperCase() + texto.slice(1)
}

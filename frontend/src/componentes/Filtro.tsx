interface Propriedades {
  rotulo: string
  valor: string
  opcoes: [valor: string, texto: string][]
  todos?: string
  aoMudar: (valor: string) => void
}

export function Filtro({ rotulo, valor, opcoes, todos = 'Todos', aoMudar }: Propriedades) {
  return (
    <label className="campo">
      <span>{rotulo}</span>
      <select value={valor} onChange={(e) => aoMudar(e.target.value)}>
        <option value="">{todos}</option>
        {opcoes.map(([v, texto]) => <option key={v} value={v}>{texto}</option>)}
      </select>
    </label>
  )
}

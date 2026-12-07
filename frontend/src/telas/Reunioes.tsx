import { Link } from 'react-router'
import type { Pagina, Planta, Reuniao } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { Estados } from '../componentes/Estados'
import { Filtro } from '../componentes/Filtro'
import { Icone } from '../componentes/Icone'
import { Paginacao } from '../componentes/Paginacao'
import { SituacaoTempo } from '../componentes/SituacaoTempo'
import { formatarData, formatarDuracao, rotular } from '../formato'
import { OPCOES_DE_NIVEL } from '../niveis'
import { useFiltros } from '../useFiltros'

const TURNOS: [string, string][] = [['A', 'A (06h–14h)'], ['B', 'B (14h–22h)'], ['C', 'C (22h–06h)']]

function Tabela({ itens }: { itens: Reuniao[] }) {
  return (
    <div className="cartao tabela-larga">
      <table>
        <thead>
          <tr>
            <th>Reunião</th><th>Data</th><th>Planta</th><th>Nível</th><th>Status</th><th>Duração</th>
            <th className="numerico">Presença</th><th className="numerico">PIAPS</th><th className="numerico">Planos abertos</th>
          </tr>
        </thead>
        <tbody>
          {itens.map((r) => (
            <tr key={r.id}>
              <td data-rotulo="Reunião"><Link to={`/reunioes/${r.id}`}>#{r.id}</Link></td>
              <td data-rotulo="Data">{formatarData(r.data_reuniao)}</td>
              <td data-rotulo="Planta">{r.planta_nome}</td>
              <td data-rotulo="Nível">{r.nivel}</td>
              <td data-rotulo="Status">{rotular(r.status)}</td>
              <td data-rotulo="Duração">
                {formatarDuracao(r.campo_timer_segundos)}
                <br />
                <SituacaoTempo codigo={r.status_tempo} />
              </td>
              <td data-rotulo="Presença" className="numerico">{r.total_presentes} de {r.total_participantes}</td>
              <td data-rotulo="PIAPS" className="numerico">{r.total_piaps}</td>
              <td data-rotulo="Planos abertos" className="numerico">{r.total_planos_abertos}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

export function Reunioes() {
  const filtros = useFiltros(['plantaId', 'nivel', 'turno'])
  const plantas = useConsulta<Planta[]>('/api/plantas')
  const consulta = useConsulta<Pagina<Reuniao>>(`/api/reunioes?${filtros.consulta}`)

  return (
    <>
      <header className="cartao cabecalho">
        <h1 className="com-icone"><Icone nome="reuniao" />Reuniões</h1>
        <div className="filtros">
          <Filtro
            rotulo="Planta"
            todos="Todas"
            valor={filtros.valor('plantaId')}
            opcoes={(plantas.dados ?? []).map((p) => [String(p.id), p.nome])}
            aoMudar={(v) => filtros.filtrar('plantaId', v)}
          />
          <Filtro rotulo="Nível" valor={filtros.valor('nivel')} opcoes={OPCOES_DE_NIVEL} aoMudar={(v) => filtros.filtrar('nivel', v)} />
          <Filtro rotulo="Turno" valor={filtros.valor('turno')} opcoes={TURNOS} aoMudar={(v) => filtros.filtrar('turno', v)} />
        </div>
      </header>
      <Estados
        carregando={consulta.carregando}
        erro={consulta.erro}
        vazio={consulta.dados?.itens.length === 0}
        textoVazio="Nenhuma reunião para estes filtros."
        aoTentar={consulta.recarregar}
      >
        {() => <Tabela itens={consulta.dados!.itens} />}
      </Estados>
      {consulta.dados && (
        <Paginacao offset={filtros.offset} quantidade={consulta.dados.itens.length} temMais={consulta.dados.tem_mais} aoMudar={filtros.irPara} />
      )}
    </>
  )
}

import { useId } from 'react'
import type { Escalonamento, Pagina } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { Estados } from '../componentes/Estados'
import { Filtro } from '../componentes/Filtro'
import { Icone } from '../componentes/Icone'
import { LinhaDoTempo } from '../componentes/LinhaDoTempo'
import { Paginacao } from '../componentes/Paginacao'
import { formatarDataHora, rotular } from '../formato'
import { OPCOES_DE_NIVEL } from '../niveis'
import { useFiltros } from '../useFiltros'

const MOVIMENTOS: Record<string, string> = {
  ESCALONAMENTO_DIRETO: 'Escalonamento direto',
  ESCALONAMENTO_ACELERADO: 'Escalonamento acelerado',
  ESCALONAMENTO_EMERGENCIAL: 'Escalonamento emergencial',
  REABERTURA_MESMO_NIVEL: 'Reabertura no mesmo nível',
  DEVOLUCAO_NIVEL_INFERIOR: 'Devolução a nível inferior',
  INDEFINIDO: 'Movimento indefinido',
}

function Cartao({ item }: { item: Escalonamento }) {
  const titulo = useId()
  const piap = item.piap_resumo
  return (
    <article className="cartao" aria-labelledby={titulo}>
      <header>
        <h2 id={titulo}>Escalonamento #{item.id}</h2>
        <span className="marcador">{MOVIMENTOS[item.tipo_movimento] ?? rotular(item.tipo_movimento)}</span>
      </header>
      <LinhaDoTempo atual={item} anteriores={item.cadeia_anterior} />
      <p>{piap ? `PIAP #${item.piap_id}: ${piap.problema ?? 'N/A'}` : 'PIAP N/A'}</p>
      <p>{item.motivo || 'Motivo não informado.'}</p>
      <p className="secundario">
        {formatarDataHora(item.criado_em)}{piap?.status && ` · PIAP ${rotular(piap.status).toLowerCase()}`}
      </p>
    </article>
  )
}

export function Escalonamentos() {
  const filtros = useFiltros(['nivelOrigem', 'nivelDestino'])
  const consulta = useConsulta<Pagina<Escalonamento>>(`/api/escalonamentos?${filtros.consulta}`)

  return (
    <>
      <header className="cartao cabecalho">
        <h1 className="com-icone"><Icone nome="escala" />Escalonamentos</h1>
        <div className="filtros">
          <Filtro rotulo="Origem" todos="Todas" valor={filtros.valor('nivelOrigem')} opcoes={OPCOES_DE_NIVEL} aoMudar={(v) => filtros.filtrar('nivelOrigem', v)} />
          <Filtro rotulo="Destino" valor={filtros.valor('nivelDestino')} opcoes={OPCOES_DE_NIVEL} aoMudar={(v) => filtros.filtrar('nivelDestino', v)} />
        </div>
      </header>
      <Estados
        carregando={consulta.carregando}
        erro={consulta.erro}
        vazio={consulta.dados?.itens.length === 0}
        textoVazio="Nenhum escalonamento para estes filtros."
        aoTentar={consulta.recarregar}
      >
        {() => <div className="grade-piaps">{consulta.dados!.itens.map((e) => <Cartao key={e.id} item={e} />)}</div>}
      </Estados>
      {consulta.dados && (
        <Paginacao offset={filtros.offset} quantidade={consulta.dados.itens.length} temMais={consulta.dados.tem_mais} aoMudar={filtros.irPara} />
      )}
    </>
  )
}

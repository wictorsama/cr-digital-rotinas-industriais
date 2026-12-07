import type { Pagina, Piap } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { CartaoPiap } from '../componentes/CartaoPiap'
import { Estados } from '../componentes/Estados'
import { Filtro } from '../componentes/Filtro'
import { Icone } from '../componentes/Icone'
import { Paginacao } from '../componentes/Paginacao'
import { rotular } from '../formato'
import { useFiltros } from '../useFiltros'

const STATUS: [string, string][] = ['ABERTO', 'EM_ANALISE', 'EM_TRATATIVA', 'CONCLUIDO'].map((s) => [s, rotular(s)])
const TOP3: [string, string][] = [['true', 'Somente Top 3'], ['false', 'Fora do Top 3']]

export function Piaps() {
  const filtros = useFiltros(['status', 'top3'])
  const consulta = useConsulta<Pagina<Piap>>(`/api/piaps?${filtros.consulta}`)

  return (
    <>
      <header className="cartao cabecalho">
        <h1 className="com-icone"><Icone nome="piap" />PIAPS</h1>
        <div className="filtros">
          <Filtro rotulo="Status" valor={filtros.valor('status')} opcoes={STATUS} aoMudar={(v) => filtros.filtrar('status', v)} />
          <Filtro rotulo="Top 3" valor={filtros.valor('top3')} opcoes={TOP3} aoMudar={(v) => filtros.filtrar('top3', v)} />
        </div>
      </header>
      <Estados
        carregando={consulta.carregando}
        erro={consulta.erro}
        vazio={consulta.dados?.itens.length === 0}
        textoVazio="Nenhum PIAP para estes filtros."
        aoTentar={consulta.recarregar}
      >
        {() => <div className="grade-piaps">{consulta.dados!.itens.map((p) => <CartaoPiap key={p.id} piap={p} />)}</div>}
      </Estados>
      {consulta.dados && (
        <Paginacao offset={filtros.offset} quantidade={consulta.dados.itens.length} temMais={consulta.dados.tem_mais} aoMudar={filtros.irPara} />
      )}
    </>
  )
}

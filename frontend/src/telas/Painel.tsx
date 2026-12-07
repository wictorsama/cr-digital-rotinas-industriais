import type { Dashboard, Kpi, Snapshot } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { CartaoKpi } from '../componentes/CartaoKpi'
import { Estados } from '../componentes/Estados'
import { GraficoTendencia } from '../componentes/GraficoTendencia'
import { Icone } from '../componentes/Icone'
import { QuadroDoMapa } from '../componentes/QuadroDoMapa'
import { ReunioesRecentes } from '../componentes/ReunioesRecentes'
import { Semaforo } from '../componentes/Semaforo'
import { SeletorDePlanta } from '../componentes/SeletorDePlanta'
import { comUnidade, formatarData } from '../formato'
import { SAUDE } from '../saude'
import { usePlanta } from '../usePlanta'

const INDICADORES = [
  { nome: 'OEE', campo: 'oee' },
  { nome: 'Delay', campo: 'delay' },
  { nome: 'Speed Loss', campo: 'speed_loss' },
  { nome: 'Waste', campo: 'waste' },
] as const

// Quando há mais de um snapshot no mesmo dia, vale o de maior id.
function umPorDia(snapshots: Snapshot[]) {
  const porDia = new Map<string, Snapshot>()
  for (const s of snapshots) {
    const atual = porDia.get(s.periodo)
    if (!atual || s.id > atual.id) porDia.set(s.periodo, s)
  }
  return [...porDia.values()].sort((a, b) => a.periodo.localeCompare(b.periodo))
}

function foraDaMeta(kpis: Kpi[]) {
  const peso = (k: Kpi) => (k.semaforo === 'VERMELHO' ? 0 : 1)
  return kpis.filter((k) => k.semaforo !== 'VERDE').sort((a, b) => peso(a) - peso(b) || a.nome.localeCompare(b.nome))
}

function Conteudo({ dados }: { dados: Dashboard }) {
  const dias = umPorDia(dados.snapshots)
  const recente = dias[dias.length - 1]
  const atencao = foraDaMeta(recente.kpis)
  const saude = dados.saude_operacional ? SAUDE[dados.saude_operacional] : undefined

  return (
    <>
      <div className="area-kpis">
        <p className="secundario">Medições de {formatarData(recente.periodo)}</p>
        <div className="grade-kpis">
          {INDICADORES.map(({ nome, campo }) => (
            <CartaoKpi key={nome} nome={nome} kpi={recente.kpis.find((k) => k.nome === nome)} serie={dias.map((s) => s[campo])} />
          ))}
        </div>
      </div>
      <section className="cartao atencao" aria-labelledby="titulo-atencao">
        <header>
          <h2 id="titulo-atencao" className="com-icone"><Icone nome="piap" />Precisa de atenção</h2>
          {saude && <Semaforo cor={saude.cor} rotulo={saude.texto} />}
        </header>
        <p className="secundario">Saúde calculada sobre os últimos {dados.snapshots.length} snapshots.</p>
        {atencao.length === 0 ? (
          <p className="secundario">Nenhum indicador fora da meta no dia.</p>
        ) : (
          <ul>
            {atencao.map((k) => (
              <li key={k.indicador_id}>
                <Semaforo cor={k.semaforo} />
                <strong>{k.nome}</strong>
                <span>{comUnidade(k.valor_efetivo, k.unidade)} · meta {comUnidade(k.meta, k.unidade)}</span>
              </li>
            ))}
          </ul>
        )}
      </section>
      <div className="grade-graficos">
        {INDICADORES.map(({ nome, campo }) => (
          <GraficoTendencia key={nome} titulo={nome} unidade="%" pontos={dias.map((s) => ({ periodo: s.periodo, valor: s[campo] }))} />
        ))}
      </div>
    </>
  )
}

function DaPlanta({ id }: { id: string }) {
  const consulta = useConsulta<Dashboard>(`/api/dashboard/${encodeURIComponent(id)}?dias=30`)
  return (
    <Estados
      carregando={consulta.carregando}
      erro={consulta.erro}
      vazio={consulta.dados?.snapshots.length === 0}
      textoVazio="Nenhum snapshot para esta planta."
      aoTentar={consulta.recarregar}
    >
      {() => <Conteudo dados={consulta.dados!} />}
    </Estados>
  )
}

export function Painel() {
  const { plantas, escolhida, escolher } = usePlanta()

  return (
    <>
      <header className="cartao cabecalho">
        <h1 className="com-icone"><Icone nome="painel" />Painel</h1>
        {plantas.dados && plantas.dados.length > 0 && (
          <SeletorDePlanta plantas={plantas.dados} escolhida={escolhida} aoEscolher={escolher} />
        )}
      </header>
      <Estados
        carregando={plantas.carregando}
        erro={plantas.erro}
        vazio={plantas.dados?.length === 0}
        textoVazio="Nenhuma planta cadastrada."
        aoTentar={plantas.recarregar}
      >
        {() => (
          <div className="painel">
            <DaPlanta id={escolhida} />
            <QuadroDoMapa plantas={plantas.dados!} escolhida={escolhida} aoEscolher={escolher} />
            <ReunioesRecentes planta={escolhida} />
          </div>
        )}
      </Estados>
    </>
  )
}

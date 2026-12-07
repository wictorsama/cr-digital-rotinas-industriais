import type { Dashboard } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { Estados } from '../componentes/Estados'
import { Icone } from '../componentes/Icone'
import { QuadroDoMapa } from '../componentes/QuadroDoMapa'
import { Semaforo } from '../componentes/Semaforo'
import { comUnidade, formatarData } from '../formato'
import { SAUDE } from '../saude'
import { usePlanta } from '../usePlanta'

function Detalhe({ id }: { id: string }) {
  const consulta = useConsulta<Dashboard>(`/api/dashboard/${encodeURIComponent(id)}?dias=1`)
  return (
    <Estados
      carregando={consulta.carregando}
      erro={consulta.erro}
      vazio={consulta.dados?.snapshots.length === 0}
      textoVazio="Nenhum snapshot para esta planta."
      aoTentar={consulta.recarregar}
    >
      {() => {
        const { planta, saude_operacional: codigo, snapshots } = consulta.dados!
        const dia = snapshots[0]
        const saude = codigo ? SAUDE[codigo] : undefined
        return (
          <section className="cartao" aria-label={planta.nome}>
            <header><h2>{planta.nome}</h2></header>
            {saude && <Semaforo cor={saude.cor} rotulo={saude.texto} />}
            <p className="kpi-valor">{comUnidade(dia.oee, '%')}</p>
            <p className="secundario">OEE em {formatarData(dia.periodo)}</p>
            <div className="pilha">
              {dia.kpis.map((k) => (
                <div key={k.indicador_id} className="bloco-interno linha">
                  <div><strong>{k.nome}</strong><p className="secundario">meta {comUnidade(k.meta, k.unidade)}</p></div>
                  <Semaforo cor={k.semaforo} rotulo={comUnidade(k.valor_efetivo, k.unidade)} />
                </div>
              ))}
            </div>
          </section>
        )
      }}
    </Estados>
  )
}

export function Fabrica() {
  const { plantas, escolhida, escolher } = usePlanta()
  return (
    <>
      <header className="cartao cabecalho">
        <h1 className="com-icone"><Icone nome="fabrica" />Fábrica viva</h1>
      </header>
      <Estados
        carregando={plantas.carregando}
        erro={plantas.erro}
        vazio={plantas.dados?.length === 0}
        textoVazio="Nenhuma planta cadastrada."
        aoTentar={plantas.recarregar}
      >
        {() => (
          <div className="fabrica">
            <QuadroDoMapa plantas={plantas.dados!} escolhida={escolhida} aoEscolher={escolher} />
            <div><Detalhe id={escolhida} /></div>
          </div>
        )}
      </Estados>
    </>
  )
}

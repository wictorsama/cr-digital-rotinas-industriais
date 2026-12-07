import type { ComponentProps } from 'react'
import { Icone } from './Icone'
import { MapaUnidades } from './MapaUnidades'
import { Semaforo } from './Semaforo'

export function QuadroDoMapa(propriedades: ComponentProps<typeof MapaUnidades>) {
  return (
    <section className="cartao quadro-mapa" aria-labelledby="titulo-mapa">
      <header>
        <h2 id="titulo-mapa" className="com-icone"><Icone nome="fabrica" />Fábrica viva</h2>
        <span className="secundario">Situação no último dia medido · toque numa unidade</span>
      </header>
      <MapaUnidades {...propriedades} />
      <p className="legenda">
        <Semaforo cor="VERDE" rotulo="Estável" />
        <Semaforo cor="AMARELO" rotulo="Atenção" />
        <Semaforo cor="VERMELHO" rotulo="Crítico" />
        <span className="secundario">Linhas em movimento: unidades que pedem o N4</span>
      </p>
    </section>
  )
}

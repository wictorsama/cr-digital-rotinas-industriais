import { type ReactNode, useId } from 'react'
import { Link, useParams } from 'react-router'
import type { Resumo } from '../api/tipos'
import { useConsulta } from '../api/useConsulta'
import { BarraPilar } from '../componentes/BarraPilar'
import { Estados } from '../componentes/Estados'
import { Semaforo } from '../componentes/Semaforo'
import { comUnidade, formatarData, formatarDataHora, formatarDuracao, rotular } from '../formato'

const CORES = ['VERDE', 'AMARELO', 'VERMELHO'] as const

function Secao({ titulo, extra, vazio, textoVazio, children }: {
  titulo: string; extra?: ReactNode; vazio?: boolean; textoVazio?: string; children: ReactNode
}) {
  const id = useId()
  return (
    <section className="cartao" aria-labelledby={id}>
      <header><h2 id={id}>{titulo}</h2>{extra}</header>
      {vazio ? <p className="secundario">{textoVazio}</p> : children}
    </section>
  )
}

function Conteudo({ dados }: { dados: Resumo }) {
  const { reuniao, participantes, pilares, indicadores, planos_acao: planos, piaps, comentarios } = dados
  const maior = Math.max(0, ...pilares.map((p) => p.timer_segundos))
  const presentes = participantes.filter((p) => p.presente).length
  const nomes = new Map(participantes.map((p) => [p.pessoa_id, p.nome]))

  return (
    <>
      <Secao titulo="Dados">
        <dl className="dados">
          <div><dt>Planta</dt><dd>{reuniao.planta?.nome ?? 'N/A'}</dd></div>
          <div><dt>Nível</dt><dd>{reuniao.nivel}</dd></div>
          <div><dt>Data</dt><dd>{formatarData(reuniao.data_reuniao)} {reuniao.dia_semana}</dd></div>
          <div><dt>Status</dt><dd>{rotular(reuniao.status)}</dd></div>
          <div><dt>Início</dt><dd>{formatarDataHora(reuniao.inicio)}</dd></div>
          <div><dt>Fim</dt><dd>{formatarDataHora(reuniao.fim)}</dd></div>
          <div><dt>Cronômetro</dt><dd>{formatarDuracao(reuniao.campo_timer_segundos)}</dd></div>
        </dl>
        <p>{reuniao.resumo_texto || <span className="secundario">Sem síntese registrada.</span>}</p>
      </Secao>

      <Secao
        titulo="Presença"
        extra={participantes.length > 0 && <span className="secundario">{presentes} de {participantes.length} presentes</span>}
        vazio={participantes.length === 0}
        textoVazio="Nenhum participante registrado."
      >
        <div className="rolagem">
          <table>
            <thead><tr><th>Nome</th><th>Cargo</th><th>Papel</th><th>Presença</th></tr></thead>
            <tbody>
              {participantes.map((p) => (
                <tr key={p.pessoa_id}>
                  <td>{p.nome}</td><td>{p.cargo ?? 'N/A'}</td><td>{p.papel}</td><td>{p.presente ? 'Presente' : 'Ausente'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </Secao>

      <Secao
        titulo="Tempo por pilar"
        extra={pilares.length > 0 && (
          <span className="secundario">Total <span>{formatarDuracao(dados.tempo_total_pilares_segundos)}</span></span>
        )}
        vazio={pilares.length === 0}
        textoVazio="Nenhum pilar cronometrado."
      >
        <ul className="lista">{pilares.map((p) => <BarraPilar key={p.pilar_id} pilar={p} maior={maior} />)}</ul>
      </Secao>

      <Secao titulo="Indicadores" vazio={indicadores.length === 0} textoVazio="Nenhum indicador nesta reunião.">
        <div className="rolagem">
          <table>
            <thead>
              <tr><th>Indicador</th><th>Origem</th><th className="numerico">Valor</th><th className="numerico">Meta</th><th className="numerico">Acumulado</th><th>Semáforo</th></tr>
            </thead>
            <tbody>
              {indicadores.map((i) => (
                <tr key={i.id}>
                  <td>{i.nome} {i.override_valor !== null && <span className="marcador" title={`Valor medido: ${comUnidade(i.real, i.unidade)}`}>Override</span>}</td>
                  <td>{rotular(i.origem)}</td>
                  <td className="numerico">{comUnidade(i.valor_efetivo, i.unidade)}</td>
                  <td className="numerico">{comUnidade(i.meta, i.unidade)}</td>
                  <td className="numerico">{comUnidade(i.acumulado, i.unidade)}</td>
                  <td><Semaforo cor={i.semaforo} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </Secao>

      <Secao titulo="Planos de ação" vazio={planos.length === 0} textoVazio="Nenhum plano de ação.">
        <ul className="lista">
          {planos.map((p) => {
            const cor = CORES.find((c) => c === p.semaforo)
            return (
              <li key={p.id}>
                <header className="linha">
                  <strong>{p.descricao}</strong>
                  {cor && <Semaforo cor={cor} />}
                </header>
                <p className="secundario">
                  Responsável: <span>{p.dono?.nome ?? 'N/A'}</span> · Prazo: {p.prazo ? formatarData(p.prazo) : '—'} · {rotular(p.status)}
                </p>
                {p.comentarios.map((c, i) => (
                  <blockquote key={i}><p>{c.texto}</p><span className="secundario">{formatarDataHora(c.criado_em)}</span></blockquote>
                ))}
              </li>
            )
          })}
        </ul>
      </Secao>

      <Secao titulo="PIAPS" vazio={piaps.length === 0} textoVazio="Nenhum PIAP aberto nesta reunião.">
        <ul className="lista">
          {piaps.map((p) => (
            <li key={p.id}>
              <header className="linha"><strong>{p.problema}</strong>{p.top3 && <span className="marcador">Top 3</span>}</header>
              <p className="secundario">
                Autor: {(p.criado_por_id !== null && nomes.get(p.criado_por_id)) || 'N/A'} · {rotular(p.status)} · {formatarDataHora(p.criado_em)}
              </p>
              <p>Impacto: {p.impacto || '—'}</p>
              <p>Ação imediata: {p.acao_imediata || '—'}</p>
              {p.escalonamentos.length > 0 && (
                <p className="secundario">
                  Escalonamentos: {p.escalonamentos.map((e) => `${e.nivel_origem} → ${e.nivel_destino}`).join(', ')}
                </p>
              )}
            </li>
          ))}
        </ul>
      </Secao>

      <Secao titulo="Comentários" vazio={comentarios.length === 0} textoVazio="Nenhum comentário.">
        <ul className="lista">
          {comentarios.map((c) => (
            <li key={c.id}><p>{c.texto}</p><p className="secundario">{c.autor} · {formatarDataHora(c.criado_em)}</p></li>
          ))}
        </ul>
      </Secao>
    </>
  )
}

export function ResumoReuniao() {
  const { id = '' } = useParams()
  const consulta = useConsulta<Resumo>(`/api/reunioes/${encodeURIComponent(id)}/resumo`)

  return (
    <>
      <header className="cabecalho">
        <h1>Reunião #{id}</h1>
        <Link to="/reunioes">Voltar para a lista</Link>
      </header>
      <Estados carregando={consulta.carregando} erro={consulta.erro} aoTentar={consulta.recarregar}>
        {() => <Conteudo dados={consulta.dados!} />}
      </Estados>
    </>
  )
}

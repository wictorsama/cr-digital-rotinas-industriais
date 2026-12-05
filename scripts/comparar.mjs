#!/usr/bin/env node
// Compara as respostas do sistema legado com as da nova API e mede a latência das rotas.
// Uso: node scripts/comparar.mjs [--sem-medir]
// Variáveis: LEGADO (http://localhost:3300), NOVO (http://localhost:3310)

const LEGADO = process.env.LEGADO ?? 'http://localhost:3300';
const NOVO = process.env.NOVO ?? 'http://localhost:3310';
const AQUECIMENTO = 3;
const CHAMADAS = 30;

const ROTAS = [
  '/health',
  '/api/reunioes',
  '/api/reunioes?plantaId=1',
  '/api/reunioes?nivel=N1',
  '/api/reunioes?plantaId=2&nivel=N2',
  '/api/reunioes?turno=A',
  '/api/reunioes?turno=TARDE',
  '/api/reunioes?turno=C',
  '/api/reunioes?turno=X',
  '/api/reunioes?plantaId=abc',
  '/api/dashboard/1',
  '/api/dashboard/2?dias=5',
  '/api/dashboard/3?dias=30',
  '/api/dashboard/1?dias=99',
  '/api/dashboard/999999',
  '/api/dashboard/abc',
  '/api/piaps',
  '/api/piaps?status=ABERTO',
  '/api/piaps?top3=true',
  '/api/piaps?status=CONCLUIDO&top3=false',
  '/api/escalonamentos',
  '/api/escalonamentos?nivelOrigem=N1',
  '/api/escalonamentos?nivelDestino=N3',
  '/api/escalonamentos?nivelOrigem=N1&nivelDestino=N2',
  '/api/escalonamentos?nivelOrigem=N9',
  '/api/reunioes/1/resumo',
  '/api/reunioes/2/resumo',
  '/api/reunioes/57/resumo',
  '/api/reunioes/500/resumo',
  '/api/reunioes/999999/resumo',
  '/api/reunioes/abc/resumo',
];

const ROTAS_MEDIDAS = [
  '/health',
  '/api/reunioes',
  '/api/dashboard/1',
  '/api/piaps',
  '/api/escalonamentos',
  '/api/reunioes/1/resumo',
];

const SEMPRE_IGNORADOS = new Set(['tempo_ms', 'consultas_sql']);

// Campos acrescentados pela nova API, por caminho (índices de lista removidos).
const ACRESCIMOS = new Set([
  'limit', 'offset', 'tem_mais',
  'itens.prioridade', 'itens.status_tempo', 'itens.tipo_movimento', 'itens.cadeia_anterior',
  'saude_operacional', 'snapshots.total_medicoes',
  'indicadores.meta', 'piaps.prioridade', 'reuniao.status_tempo',
]);

// Listas que o legado devolve sem ordem definida (diferença 4).
const CHAVE_DE_ORDEM = {
  participantes: 'pessoa_id',
  pilares: 'pilar_id',
  indicadores: 'id',
  planos_acao: 'id',
  piaps: 'id',
  comentarios: 'id',
  escalonamentos: 'id',
};

const ehObjeto = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const temVirgula = (v) => typeof v === 'string' && v.includes(',');

function comparar(legado, novo, rota) {
  const inexplicadas = [];
  const rotuladas = new Map();
  const rotular = (n, caminho) => {
    if (!rotuladas.has(n)) rotuladas.set(n, []);
    rotuladas.get(n).push(caminho);
  };

  // Decide se uma divergência de valor é uma das diferenças intencionais.
  function motivo(chave, a, b, paiA, paiB) {
    if (rota === '/health' && chave === 'servico') return 7;
    if (!paiA || !paiB) return null;
    if (chave === 'semaforo' && a === 'VERDE' && b === 'AMARELO' && rota.endsWith('/resumo')
        && /oee/i.test(paiB.nome ?? '') && paiB.valor_efetivo >= 75 && paiB.valor_efetivo < 85) return 1;
    if (temVirgula(paiB.override_valor) && ['valor_efetivo', 'semaforo'].includes(chave)) return 8;
    if ('medicao_id' in paiB) {
      // As linhas repetidas de meta têm o mesmo valor; só o tipo de período varia entre elas.
      if (chave === 'tipo_periodo') return 3;
    }
    return null;
  }

  function valor(a, b, caminho, chave, paiA, paiB, forma) {
    if (Array.isArray(a) && Array.isArray(b)) return lista(a, b, caminho, chave, forma);
    if (ehObjeto(a) && ehObjeto(b)) return objeto(a, b, caminho, forma);
    if (typeof a === 'number' && typeof b === 'number' && Math.abs(a - b) < 1e-9) return;
    if (a === b) return;
    const n = motivo(chave, a, b, paiA, paiB);
    if (n) return rotular(n, caminho);
    inexplicadas.push(`${caminho}: legado=${JSON.stringify(a)} novo=${JSON.stringify(b)}`);
  }

  function objeto(a, b, caminho, forma) {
    for (const chave of new Set([...Object.keys(a), ...Object.keys(b)])) {
      if (SEMPRE_IGNORADOS.has(chave)) continue;
      const onde = caminho ? `${caminho}.${chave}` : chave;
      const formaFilho = forma ? `${forma}.${chave}` : chave;
      if (!(chave in a)) {
        if (rota === '/health' || !ACRESCIMOS.has(formaFilho)) inexplicadas.push(`${onde}: só no novo`);
        continue;
      }
      if (!(chave in b)) {
        if (rota === '/health') rotular(7, onde);
        else if (chave === 'detalhe') rotular(5, onde);
        else inexplicadas.push(`${onde}: só no legado`);
        continue;
      }
      valor(a[chave], b[chave], onde, chave, a, b, formaFilho);
    }
  }

  function lista(a, b, caminho, chave, forma) {
    if (chave === 'kpis') return kpis(a, b, caminho, forma);
    const ordem = CHAVE_DE_ORDEM[chave];
    if (ordem && a.every(ehObjeto)) {
      const por = (x, y) => x[ordem] - y[ordem];
      const [ordenadaA, ordenadaB] = [[...a].sort(por), [...b].sort(por)];
      if (a.some((x, i) => x[ordem] !== ordenadaA[i][ordem])) rotular(4, caminho);
      // Os cinco comentários mais recentes podem empatar no horário.
      if (chave === 'comentarios' && a.length === 5 && b.length === 5) {
        const horarios = (l) => l.map((c) => c.criado_em).sort().join();
        if (horarios(a) === horarios(b) && ordenadaA.some((x, i) => x.id !== ordenadaB[i].id)) {
          return rotular(4, caminho);
        }
      }
      [a, b] = [ordenadaA, ordenadaB];
    }
    if (a.length !== b.length) {
      inexplicadas.push(`${caminho}: legado tem ${a.length} itens, novo tem ${b.length}`);
    }
    for (let i = 0; i < Math.min(a.length, b.length); i++) {
      valor(a[i], b[i], `${caminho}[${i}]`, chave, null, null, forma);
    }
  }

  // O legado traz até 8 medições quaisquer; a nova API traz uma por indicador (diferença 2).
  function kpis(a, b, caminho, forma) {
    const porMedicao = new Map(a.map((k) => [k.medicao_id, k]));
    const indicadores = new Set(b.map((k) => k.indicador_id));
    if (indicadores.size !== b.length) inexplicadas.push(`${caminho}: indicador repetido no novo`);
    for (const k of a) {
      if (!indicadores.has(k.indicador_id)) inexplicadas.push(`${caminho}: indicador ${k.indicador_id} sumiu`);
    }
    for (const k of b) {
      const mesmo = porMedicao.get(k.medicao_id);
      if (mesmo) objeto(mesmo, k, `${caminho}{${k.medicao_id}}`, forma);
      else rotular(2, `${caminho}{${k.medicao_id}}`);
    }
    if (a.length !== b.length) rotular(2, caminho);
  }

  valor(legado, novo, '', '', null, null, '');
  return { inexplicadas, rotuladas };
}

async function chamar(base, rota) {
  const inicio = performance.now();
  const resposta = await fetch(base + rota);
  const texto = await resposta.text();
  return { status: resposta.status, corpo: JSON.parse(texto), ms: performance.now() - inicio };
}

function percentil(tempos, p) {
  const ordenados = [...tempos].sort((x, y) => x - y);
  return ordenados[Math.ceil((p / 100) * ordenados.length) - 1];
}

async function medir(base, rota) {
  for (let i = 0; i < AQUECIMENTO; i++) await chamar(base, rota);
  const tempos = [];
  for (let i = 0; i < CHAMADAS; i++) tempos.push((await chamar(base, rota)).ms);
  return { p50: percentil(tempos, 50), p95: percentil(tempos, 95) };
}

let falhas = 0;
console.log(`Legado: ${LEGADO}\nNovo:   ${NOVO}\n`);

for (const rota of ROTAS) {
  const [a, b] = [await chamar(LEGADO, rota), await chamar(NOVO, rota)];
  const { inexplicadas, rotuladas } = comparar(a.corpo, b.corpo, rota);
  if (a.status !== b.status) inexplicadas.unshift(`status: legado=${a.status} novo=${b.status}`);
  const rotulos = [...rotuladas].sort(([x], [y]) => x - y)
    .map(([n, onde]) => `diferença ${n} (${onde.length}x)`).join(', ');
  console.log(`${inexplicadas.length ? 'FALHA' : 'ok   '} ${rota}${rotulos ? '  ' + rotulos : ''}`);
  for (const linha of inexplicadas.slice(0, 10)) console.log(`      ${linha}`);
  if (inexplicadas.length > 10) console.log(`      ... e mais ${inexplicadas.length - 10}`);
  falhas += inexplicadas.length;
}

if (!process.argv.includes('--sem-medir')) {
  console.log(`\nLatência em ms (${CHAMADAS} chamadas após ${AQUECIMENTO} de aquecimento)\n`);
  console.log('| Rota | Legado p50 | Legado p95 | Novo p50 | Novo p95 |');
  console.log('|---|---:|---:|---:|---:|');
  for (const rota of ROTAS_MEDIDAS) {
    const [a, b] = [await medir(LEGADO, rota), await medir(NOVO, rota)];
    const n = (v) => v.toFixed(1);
    console.log(`| \`${rota}\` | ${n(a.p50)} | ${n(a.p95)} | ${n(b.p50)} | ${n(b.p95)} |`);
  }
}

console.log(`\nDiferenças não explicadas: ${falhas}`);
process.exit(falhas ? 1 : 0);

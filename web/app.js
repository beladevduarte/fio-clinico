'use strict';

// Pessoa e laboratórios são inventados. O leitor ainda não lê esses nomes, por isso ficam aqui.
const PACIENTE = 'João de Exemplo';
const LABORATORIOS = {
  aurora: 'Laboratório Exemplo Aurora',
  baoba: 'Baobá Exemplo',
  cais: 'Cais Exemplo',
  duna: 'Duna Exemplo',
  estuario: 'Instituto Exemplo Estuário',
};

// A cor é a da tampa do tubo em que o exame costuma ser colhido.
const GRUPOS = [
  { nome: 'Hemograma', tampa: '--roxa', exames: { HEMACIAS: 'Hemácias', HEMOGLOBINA: 'Hemoglobina', HEMATOCRITO: 'Hematócrito', VCM: 'VCM', LEUCOCITOS: 'Leucócitos', PLAQUETAS: 'Plaquetas' } },
  { nome: 'Glicemia', tampa: '--cinza', exames: { GLICOSE: 'Glicose' } },
  { nome: 'Perfil lipídico', tampa: '--amarela', exames: { COLESTEROL_TOTAL: 'Colesterol total', COLESTEROL_HDL: 'Colesterol HDL', COLESTEROL_LDL: 'Colesterol LDL', TRIGLICERIDES: 'Triglicérides' } },
  { nome: 'Tireoide e rim', tampa: '--amarela', exames: { TSH: 'TSH', CREATININA: 'Creatinina' } },
];
const NOMES = Object.assign({}, ...GRUPOS.map(g => g.exames));
const UNIDADES = {
  HEMACIAS: 'milhões/mm³', HEMOGLOBINA: 'g/dL', HEMATOCRITO: '%', VCM: 'fL', LEUCOCITOS: '/mm³', PLAQUETAS: '/mm³', TSH: 'µUI/mL',
};
const SEXO = LAUDOS[0].sexo;
const PAGINA = { largura: 595, altura: 842 };

// Tudo fica só na memória da página: nada é gravado no navegador nem enviado.
const estado = {
  laudo: LAUDOS.length - 2,
  exame: null,
  conferidos: new Set(),
  // O que foi digitado e ainda não confirmado: a tela é refeita a cada confirmação.
  rascunhos: new Map(),
  atual: LAUDOS.at(-1).itens[0].codigo,
  consulta: new Set(['HEMOGLOBINA', 'LEUCOCITOS', 'GLICOSE', 'COLESTEROL_TOTAL', 'TSH']),
  perguntas: '',
  ampliado: matchMedia('(max-width: 1000px)').matches,
};
const emRevisao = LAUDOS.at(-1);
const comoFoiLido = new Map(emRevisao.itens.map(i => [i.codigo, { ...i }]));
let revisado = false;

const $ = seletor => document.querySelector(seletor);
const tela = $('#conteudo');
const esc = texto => String(texto ?? '').replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);
const data = iso => iso.split('-').reverse().join('/');
const lab = laudo => LABORATORIOS[laudo.id.split('-').pop()];
const unidade = codigo => UNIDADES[codigo] ?? 'mg/dL';
const casas = codigo => CASAS[codigo] ?? 0;
const numero = (valor, codigo) => valor.toLocaleString('pt-BR', { minimumFractionDigits: casas(codigo), maximumFractionDigits: casas(codigo) });
const confirmados = () => revisado ? LAUDOS : LAUDOS.slice(0, -1);
const tubo = cor => `<svg width="14" height="24" viewBox="0 0 14 24" aria-hidden="true"><path d="M2.5 7v12a4.5 4.5 0 0 0 9 0V7" fill="#fff" stroke="#8fa6a2" stroke-width="1.2"/><path d="M3.1 13h7.8v6a3.9 3.9 0 0 1-7.8 0z" fill="#a33b3b"/><rect x="1" y="1" width="12" height="7" rx="1.6" fill="var(${cor})"/></svg>`;

/** Compara só com a faixa que o próprio laudo imprimiu. */
function situacao(item) {
  if (item.comparavel === null) return '';
  if (item.minimo !== null && item.comparavel < item.minimo) return 'abaixo';
  if (item.maximo !== null && item.comparavel > item.maximo) return 'acima';
  return '';
}

function regua(item) {
  const { comparavel: v, minimo, maximo } = item;
  if (v === null || (minimo === null && maximo === null)) return '';
  const baixo = minimo ?? 0;
  const alto = maximo ?? Math.max(baixo * 2, v * 1.15);
  const folga = (alto - baixo) * 0.45;
  const inicio = Math.min(minimo === null ? 0 : baixo - folga, v);
  const fim = Math.max(maximo === null ? alto : alto + folga, v);
  const em = x => (x - inicio) / (fim - inicio) * 100;
  const ponto = Math.min(98.5, Math.max(1.5, em(v)));
  return `<span class="regua" aria-hidden="true"><i style="left:${em(baixo)}%;width:${em(alto) - em(baixo)}%"></i><b class="${situacao(item) && 'fora'}" style="left:${ponto}%"></b></span>`;
}

function faixa(item) {
  const s = situacao(item);
  const posicao = s ? `<small class="situacao">${s === 'acima' ? '↑ acima' : '↓ abaixo'} da faixa do laudo</small>` : '';
  return `${regua(item)}${posicao}<small>${esc(textoDaFaixa(item, SEXO))}</small>`;
}

function porGrupo(itens) {
  return GRUPOS.map(g => ({ ...g, itens: itens.filter(i => i.codigo in g.exames) })).filter(g => g.itens.length);
}

function origem(laudo, item) {
  const [x, y, largura, altura] = item.caixa;
  const folga = 3;
  const pct = (parte, todo) => `${parte / todo * 100}%`;
  return `<aside class="folha origem" aria-label="Página de origem">
    <header><h3>${esc(item.impresso)}: ${esc(item.valor)}</h3><p>Página ${item.pagina} de ${paginas(laudo)}</p><button class="botao claro" id="ampliar" aria-pressed="${estado.ampliado}">${estado.ampliado ? 'Reduzir' : 'Ampliar'}</button></header>
    <div class="janela" tabindex="0" aria-label="Página do laudo">
      <div class="pagina ${estado.ampliado ? 'ampliada' : ''}">
        <img src="paginas/${laudo.id}-${item.pagina}.png" width="1190" height="1684" alt="Página ${item.pagina} do laudo de ${data(laudo.coleta)}, com ${esc(item.impresso)} em destaque">
        <mark style="left:${pct(x - folga, PAGINA.largura)};top:${pct(PAGINA.altura - y - altura - folga, PAGINA.altura)};width:${pct(largura + folga * 2, PAGINA.largura)};height:${pct(altura + folga * 2, PAGINA.altura)}"></mark>
      </div>
    </div>
  </aside>`;
}

const paginas = laudo => Math.max(...laudo.itens.map(i => i.pagina));

function levarAteMarca() {
  const janela = $('.janela');
  const marca = janela?.querySelector('mark');
  if (!marca) return;
  const ir = () => {
    janela.scrollTop = marca.offsetTop - janela.clientHeight / 2;
    janela.scrollLeft = marca.offsetLeft - janela.clientWidth / 2;
  };
  const imagem = janela.querySelector('img');
  if (imagem.complete) ir(); else imagem.addEventListener('load', ir, { once: true });
}

/* Fio do tempo */
function desenharFio() {
  const tempo = laudo => Date.parse(laudo.coleta);
  const [inicio, fim] = [tempo(LAUDOS[0]), tempo(LAUDOS.at(-1))];
  $('#fio').innerHTML = LAUDOS.map((laudo, i) => {
    const espera = laudo === emRevisao && !revisado;
    const marcado = rota().nome === 'revisao' ? laudo === emRevisao : rota().nome === 'laudos' && i === estado.laudo;
    return `<button class="no ${espera ? 'espera' : ''}" style="left:${(tempo(laudo) - inicio) / (fim - inicio) * 100}%" data-laudo="${i}" aria-pressed="${marcado}"><b>${data(laudo.coleta)}</b><i></i><span>${esc(lab(laudo))}</span></button>`;
  }).join('');
  $('#pendentes').textContent = revisado ? '' : emRevisao.itens.length - estado.conferidos.size || '';
}

/* Laudos */
function telaLaudos() {
  const laudo = LAUDOS[estado.laudo];
  const item = laudo.itens.find(i => i.codigo === estado.exame) ?? laudo.itens[0];
  tela.innerHTML = `<div class="dupla">
    <section>
      <div class="cabeca"><div><h2>${esc(lab(laudo))}</h2><p>Coleta em ${data(laudo.coleta)}, emissão em ${data(laudo.emissao)}. ${laudo.itens.length} resultados.</p></div></div>
      <div class="folha">${porGrupo(laudo.itens).map(g => `
        <h3 class="grupo">${tubo(g.tampa)}${g.nome}</h3>
        ${g.itens.map(i => `<button class="resultado" data-exame="${i.codigo}" aria-pressed="${i === item}">
          <span>${NOMES[i.codigo]}${i.impresso.toLowerCase() === NOMES[i.codigo].toLowerCase() ? '' : `<small>no laudo: ${esc(i.impresso)}</small>`}</span>
          <span class="valor">${esc(i.valor)} <em>${esc(i.unidade)}</em></span>
          <span>${faixa(i)}</span>
        </button>`).join('')}`).join('')}
      </div>
    </section>
    ${origem(laudo, item)}
  </div>`;
  levarAteMarca();
}

/* Evolução */
function telaEvolucao(codigo) {
  if (!Object.hasOwn(NOMES, codigo ?? '')) codigo = 'HEMOGLOBINA';
  const pontos = LAUDOS.map(laudo => ({ laudo, item: laudo.itens.find(i => i.codigo === codigo) }))
    .filter(p => p.item && p.item.comparavel !== null && confirmados().includes(p.laudo));
  const total = c => confirmados().filter(l => l.itens.some(i => i.codigo === c)).length;
  const convertido = pontos.some(p => p.item.comparavel !== Number(p.item.valor.replace(/[^\d,]/g, '').replace(',', '.')));

  tela.innerHTML = `<div class="evolucao">
    <nav class="folha lista" aria-label="Exames">${GRUPOS.map(g => `<h3 class="grupo">${tubo(g.tampa)}${g.nome}</h3>${Object.entries(g.exames).map(([c, nome]) =>
      `<a href="#/evolucao/${c}" ${c === codigo ? 'aria-current="true"' : ''}>${nome}<span>${total(c)}</span></a>`).join('')}`).join('')}</nav>
    <section>
      <div class="cabeca"><div><h2>${NOMES[codigo]}</h2><p>${pontos.length} ${pontos.length === 1 ? 'resultado' : 'resultados'}, em ${unidade(codigo)}${convertido ? '. Laudos em outra escala foram convertidos' : ''}.</p></div></div>
      <div class="folha grafico"><svg id="grafico" role="img" aria-label="Gráfico de ${NOMES[codigo]} por data de coleta. Os valores estão na tabela abaixo."></svg>
        <p class="legenda"><span><i></i>faixa impressa em cada laudo</span>${pontos.some(p => p.item.operador !== '=') ? '<span><i class="aberto"></i>fora do que o aparelho mede</span>' : ''}</p></div>
      ${revisado ? '' : `<p class="apoio" style="margin-top:14px">O laudo de ${data(emRevisao.coleta)} só entra no gráfico depois da <a href="#/revisao">revisão</a>.</p>`}
      <div class="folha tabela rolar"><table><thead><tr><th>Coleta</th><th>Como está no laudo</th><th>Faixa do laudo</th><th>Origem</th></tr></thead><tbody>
        ${pontos.slice().reverse().map(({ laudo, item }) => `<tr><td>${data(laudo.coleta)}</td><td><strong>${esc(item.valor)}</strong> ${esc(item.unidade)}</td><td>${esc(textoDaFaixa(item, SEXO).replace('Faixa: ', ''))}</td><td><a href="#/laudos/${laudo.id}/${codigo}">Ver na página ${item.pagina}</a></td></tr>`).join('')}
      </tbody></table></div>
    </section></div>`;
  desenharGrafico(codigo, pontos);
}

function desenharGrafico(codigo, pontos) {
  const svg = $('#grafico');
  if (!svg || !pontos.length) return;
  const [L, A] = [svg.clientWidth, svg.clientHeight];
  // À esquerda da faixa ficam os limites, fora do caminho da linha.
  const eixo = 66;
  const margem = { e: eixo + 38, d: 40, t: 30, b: 60 };
  const limites = pontos.flatMap(({ item }) => [item.comparavel, item.minimo, item.maximo]).filter(v => v !== null);
  let [min, max] = [Math.min(...limites), Math.max(...limites)];
  const folga = (max - min || 1) * 0.18;
  [min, max] = [Math.max(0, min - folga), max + folga];
  const tempos = pontos.map(p => Date.parse(p.laudo.coleta));
  const [t0, t1] = [Math.min(...tempos), Math.max(...tempos)];
  const x = t => t0 === t1 ? L / 2 : margem.e + (t - t0) / (t1 - t0) * (L - margem.e - margem.d);
  const y = v => A - margem.b - (v - min) / (max - min) * (A - margem.t - margem.b);

  // A faixa pode mudar de um laboratório para outro, então cada laudo desenha a sua até a metade do caminho.
  const meio = i => i < 0 ? eixo : i >= pontos.length - 1 ? L : (x(tempos[i]) + x(tempos[i + 1])) / 2;
  const faixas = pontos.map(({ item }, i) => {
    if (item.minimo === null && item.maximo === null) return '';
    const [topo, base] = [y(item.maximo ?? max), y(item.minimo ?? min)];
    return `<rect x="${meio(i - 1)}" y="${topo}" width="${meio(i) - meio(i - 1) + .5}" height="${base - topo}" fill="#cfe8e2"/>`;
  }).join('');
  const ultima = pontos.at(-1).item;
  const eixos = [ultima.maximo, ultima.minimo].filter(v => v !== null)
    .map(v => `<text text-anchor="end" x="${eixo - 8}" y="${y(v) + 5}">${numero(v, codigo)}</text>`).join('');
  const linha = pontos.map((p, i) => `${i ? 'L' : 'M'}${x(tempos[i])} ${y(p.item.comparavel)}`).join('');
  const marcas = pontos.map(({ laudo, item }, i) => {
    const [px, py] = [x(tempos[i]), y(item.comparavel)];
    const aberto = item.operador !== '=';
    const fora = situacao(item);
    // O número fica do lado de fora da curva, para a linha não passar por cima dele.
    const vizinhos = [pontos[i - 1], pontos[i + 1]].filter(Boolean).map(v => v.item.comparavel);
    const vale = vizinhos.length > 0 && vizinhos.every(v => v >= item.comparavel);
    return `<circle cx="${px}" cy="${py}" r="6.5" fill="${aberto ? '#fff' : fora ? 'var(--fora)' : 'var(--tinta)'}" stroke="${aberto ? 'var(--tinta)' : '#fff'}" stroke-width="2.5"/>
      <text class="numero ${fora && 'alterado'}" text-anchor="middle" x="${px}" y="${vale ? py + 26 : py - 14}">${aberto ? esc(item.operador) + ' ' : ''}${numero(item.comparavel, codigo)}</text>
      <text text-anchor="middle" x="${px}" y="${A - 8}">${data(laudo.coleta).slice(3)}</text>`;
  }).join('');
  svg.innerHTML = `${faixas}${eixos}<path d="${linha}" fill="none" stroke="var(--tinta)" stroke-width="2.5" stroke-linejoin="round"/>${marcas}`;
}

/* Revisão */
function telaRevisao() {
  if (revisado) {
    tela.innerHTML = `<div class="folha pronto"><h2>Nenhum laudo esperando revisão</h2><p class="apoio">O laudo de ${data(emRevisao.coleta)} foi conferido e já aparece na evolução dos exames.</p><a class="botao" href="#/evolucao/HEMOGLOBINA">Ver evolução</a></div>`;
    return;
  }

  const item = emRevisao.itens.find(i => i.codigo === estado.atual) ?? emRevisao.itens[0];
  const feitos = estado.conferidos.size;
  tela.innerHTML = `<div class="dupla revisar">
    <section>
      <div class="cabeca"><div><h2>Conferir o laudo de ${data(emRevisao.coleta)}</h2><p>Compare cada valor com a página. Só o que for confirmado entra no histórico.</p></div></div>
      <div class="andamento" role="progressbar" aria-valuemin="0" aria-valuemax="${emRevisao.itens.length}" aria-valuenow="${feitos}" aria-label="Valores conferidos"><i style="width:${feitos / emRevisao.itens.length * 100}%"></i></div>
      ${emRevisao.naoLidos.length ? `<p class="apoio falta">Confira também na página o que não foi lido: ${emRevisao.naoLidos.map(n => `${esc(n.texto)} (página ${n.pagina}, ${esc(n.motivo)})`).join('; ')}.</p>` : ''}
      <div class="folha">${emRevisao.itens.map(i => {
        const feito = estado.conferidos.has(i.codigo);
        const original = comoFoiLido.get(i.codigo).valor;
        const avisos = [...i.duvidas.map(d => `Dúvida: ${d}`), ...(feito && i.valor !== original ? [`Corrigido. A leitura foi ${original}`] : [])];
        return `<div class="conferir ${feito ? 'feito' : ''} ${i === item ? 'atual' : ''}" data-linha="${i.codigo}">
          <label for="v-${i.codigo}">${NOMES[i.codigo]}<small><span class="so-celular">Em ${esc(i.unidade)}. </span>${esc(textoDaFaixa(i, SEXO))}${avisos.map(t => `<br>${esc(t)}`).join('')}</small></label>
          <input id="v-${i.codigo}" value="${esc(estado.rascunhos.get(i.codigo) ?? i.valor)}" ${feito ? 'readonly' : ''} autocomplete="off">
          <span class="unidade apoio">${esc(i.unidade)}</span>
          <button class="botao claro" data-confirmar="${i.codigo}" aria-label="${feito ? 'Desfazer' : 'Confirmar'} ${NOMES[i.codigo]}">${feito ? 'Desfazer' : 'Confirmar'}</button>
        </div>`;
      }).join('')}</div>
      <p style="margin-top:18px"><button class="botao" id="concluir" ${feitos < emRevisao.itens.length ? 'disabled' : ''}>Incluir no histórico</button> <span class="apoio" style="margin-left:10px">${feitos} de ${emRevisao.itens.length} conferidos</span></p>
    </section>
    ${origem(emRevisao, item)}
  </div>`;
  levarAteMarca();
}

function confirmar(codigo) {
  const campo = $(`#v-${codigo}`);
  const item = emRevisao.itens.find(i => i.codigo === codigo);
  if (estado.conferidos.delete(codigo)) {
    // Volta ao que o leitor leu, mas guarda no campo o que a pessoa escreveu.
    estado.rascunhos.set(codigo, item.valor);
    Object.assign(item, comoFoiLido.get(codigo));
    estado.atual = codigo;
  } else {
    const corrigido = corrigir(comoFoiLido.get(codigo), campo.value);
    if (!corrigido) {
      campo.setCustomValidity('Escreva como no laudo. Exemplo: 4,02 ou inferior a 0,01');
      campo.reportValidity();
      return;
    }

    Object.assign(item, corrigido);
    estado.rascunhos.delete(codigo);
    estado.conferidos.add(codigo);
    estado.atual = emRevisao.itens.find(i => !estado.conferidos.has(i.codigo))?.codigo ?? codigo;
  }

  desenharFio();
  telaRevisao();
  const todos = estado.conferidos.size === emRevisao.itens.length;
  (todos ? $('#concluir') : $(`[data-confirmar="${estado.atual}"]`)).focus({ preventScroll: true });
}

/* Consulta */
function telaConsulta() {
  tela.innerHTML = `<div class="cabeca"><div><h2>Resumo para a consulta</h2><p>Escolha o que levar. O resumo mostra os valores como estão nos laudos, sem interpretação.</p></div><button class="botao" id="imprimir">Imprimir ou salvar em PDF</button></div>
    <div class="montar">
      <form class="folha opcoes"><label class="titulo" for="perguntas" style="margin-top:0">Perguntas para a consulta</label>
        <textarea id="perguntas" placeholder="Uma por linha">${esc(estado.perguntas)}</textarea>
        <span class="titulo" style="margin-top:0">Exames</span>
        ${Object.entries(NOMES).map(([c, nome]) => `<label><input type="checkbox" value="${c}" ${estado.consulta.has(c) ? 'checked' : ''}>${nome}</label>`).join('')}</form>
      <div>${revisado ? '' : `<p class="apoio falta">O laudo de ${data(emRevisao.coleta)} não está no resumo porque ainda falta <a href="#/revisao">conferir os valores</a>.</p>`}
      <article class="folha impresso" id="resumo"></article></div>
    </div>`;
  desenharResumo();
}

function desenharResumo() {
  const laudos = confirmados().slice(-3);
  const exames = Object.keys(NOMES).filter(c => estado.consulta.has(c) && laudos.some(l => l.itens.some(i => i.codigo === c)));
  const perguntas = estado.perguntas.split('\n').map(p => p.trim()).filter(Boolean);
  const celula = (laudo, codigo) => {
    const item = laudo.itens.find(i => i.codigo === codigo);
    if (!item) return '<td class="apoio">não consta</td>';
    const s = situacao(item);
    return `<td><strong>${esc(item.valor)}</strong> ${esc(item.unidade)}<small class="apoio">${esc(textoDaFaixa(item, SEXO))}</small>${s ? `<small class="situacao">${s} da faixa do laudo</small>` : ''}</td>`;
  };
  $('#resumo').innerHTML = `<header><div><h2>${PACIENTE}</h2><p class="apoio">${$('#dados-paciente').textContent}</p></div><p class="apoio">Fio Clínico<br>Dados fictícios</p></header>
    ${perguntas.length ? `<h3>Perguntas</h3><ul>${perguntas.map(p => `<li>${esc(p)}</li>`).join('')}</ul>` : ''}
    <h3>Últimos resultados</h3>
    ${exames.length ? `<div class="rolar"><table><thead><tr><th>Exame</th>${laudos.map(l => `<th>${data(l.coleta)}<br>${esc(lab(l))}</th>`).join('')}</tr></thead><tbody>${exames.map(c => `<tr><td>${NOMES[c]}</td>${laudos.map(l => celula(l, c)).join('')}</tr>`).join('')}</tbody></table></div>` : '<p class="apoio">Escolha pelo menos um exame.</p>'}
    <p class="rodape">Valores copiados dos laudos e conferidos por quem os guardou. As faixas são as impressas por cada laboratório. Este resumo não é um laudo.</p>`;
}

/* Navegação */
function rota() {
  const [nome, a, b] = location.hash.replace(/^#\//, '').split('/');
  return { nome: ['laudos', 'evolucao', 'revisao', 'consulta'].includes(nome) ? nome : 'laudos', a, b };
}

function navegar() {
  const { nome, a, b } = rota();
  if (nome === 'laudos' && a) {
    const i = LAUDOS.findIndex(l => l.id === a);
    if (i >= 0) [estado.laudo, estado.exame] = [i, b ?? null];
  }

  document.querySelectorAll('[data-tela]').forEach(l => l.dataset.tela === nome ? l.setAttribute('aria-current', 'page') : l.removeAttribute('aria-current'));
  desenharFio();
  const titulos = { laudos: 'Laudos', evolucao: Object.hasOwn(NOMES, a ?? '') ? NOMES[a] : 'Evolução', revisao: 'Revisão', consulta: 'Resumo para a consulta' };
  document.title = `${titulos[nome]} | Fio Clínico`;
  ({ laudos: telaLaudos, evolucao: () => telaEvolucao(a), revisao: telaRevisao, consulta: telaConsulta })[nome]();
}

document.addEventListener('click', evento => {
  const alvo = evento.target.closest('[data-laudo], [data-exame], [data-confirmar], #concluir, #imprimir, #ampliar, .pular');
  if (!alvo) return;
  if (alvo.matches('.pular')) {
    // O endereço guarda a tela aberta, então o atalho só move o foco.
    evento.preventDefault();
    tela.focus();
  } else if (alvo.dataset.laudo) {
    const laudo = LAUDOS[alvo.dataset.laudo];
    const destino = laudo === emRevisao && !revisado ? '#/revisao' : `#/laudos/${laudo.id}`;
    if (location.hash === destino) navegar(); else location.hash = destino;
  } else if (alvo.dataset.exame) {
    estado.exame = alvo.dataset.exame;
    telaLaudos();
    $(`[data-exame="${estado.exame}"]`).focus({ preventScroll: true });
    if (matchMedia('(max-width: 1000px)').matches) $('.origem').scrollIntoView({ block: 'start' });
  } else if (alvo.dataset.confirmar) {
    confirmar(alvo.dataset.confirmar);
  } else if (alvo.id === 'ampliar') {
    estado.ampliado = !estado.ampliado;
    alvo.textContent = estado.ampliado ? 'Reduzir' : 'Ampliar';
    alvo.setAttribute('aria-pressed', estado.ampliado);
    $('.pagina').classList.toggle('ampliada', estado.ampliado);
    levarAteMarca();
  } else if (alvo.id === 'concluir') {
    revisado = true;
    estado.laudo = LAUDOS.length - 1;
    navegar();
    tela.focus();
  } else {
    print();
  }
});

document.addEventListener('focusin', evento => {
  const linha = evento.target.closest('[data-linha]');
  if (!linha || evento.target.tagName !== 'INPUT' || linha.dataset.linha === estado.atual) return;
  estado.atual = linha.dataset.linha;
  document.querySelectorAll('.conferir').forEach(l => l.classList.toggle('atual', l === linha));
  $('.origem').outerHTML = origem(emRevisao, emRevisao.itens.find(i => i.codigo === estado.atual));
  levarAteMarca();
});

document.addEventListener('input', evento => {
  const alvo = evento.target;
  if (alvo.id === 'perguntas') estado.perguntas = alvo.value;
  else if (alvo.type === 'checkbox') estado.consulta[alvo.checked ? 'add' : 'delete'](alvo.value);
  else {
    const linha = alvo.closest('[data-linha]');
    if (linha) estado.rascunhos.set(linha.dataset.linha, alvo.value);
    return alvo.setCustomValidity?.('');
  }
  desenharResumo();
});

document.addEventListener('keydown', evento => {
  const linha = evento.target.closest('[data-linha]');
  if (evento.key === 'Enter' && linha && evento.target.tagName === 'INPUT' && !evento.target.readOnly) confirmar(linha.dataset.linha);
});

document.addEventListener('submit', evento => evento.preventDefault());
addEventListener('hashchange', () => {
  navegar();
  scrollTo(0, 0);
  // A tela é refeita: sem isto, quem usa teclado volta para o começo da página.
  if (document.activeElement === document.body) ($('.lista [aria-current]') ?? tela).focus({ preventScroll: true });
});
addEventListener('resize', () => { if (rota().nome === 'evolucao') navegar(); });

$('#nome').textContent = PACIENTE;
$('#dados-paciente').textContent = `Nascimento em ${data(LAUDOS[0].nascimento)}, sexo ${LAUDOS[0].sexo}`;
navegar();

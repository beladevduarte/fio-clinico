'use strict';

// Regras de valor da tela de revisão. Seguem as do leitor, para "0.012" não virar 12 em nenhum dos dois.

/** Exames em que o resultado nunca chega a mil: neles, "2.345" é 2,345. */
const CASAS = { HEMACIAS: 2, HEMOGLOBINA: 1, HEMATOCRITO: 1, VCM: 1, TSH: 2, CREATININA: 2 };

/** Lê "4,02", "12.230" ou "inferior a 0,01". Devolve nulo se não houver um número só. */
function lerValor(texto, item) {
  const m = texto.trim().match(/^(<|≤|inferior a|menor que|abaixo de|até|>|≥|superior a|maior que|acima de)?\s*(\d{1,3}(?:\.\d{3})+(?:,\d+)?|\d+(?:[.,]\d+)?)$/i);
  if (!m) return null;
  const operador = !m[1] ? '=' : /^(<|≤|inf|men|aba|até)/i.test(m[1]) ? '<' : '>';
  const umPonto = /^(\d+)\.(\d+)$/.exec(m[2]);
  const decimal = umPonto && (umPonto[2].length !== 3 || umPonto[1] === '0' || item.codigo in CASAS || item.fator === 1000);
  return { operador, valor: Number(decimal ? m[2] : m[2].replaceAll('.', '').replace(',', '.')) };
}

/** O item com o valor que a pessoa confirmou. Unidade sem conversão conhecida continua fora do gráfico. */
function corrigir(item, texto) {
  const lido = lerValor(texto, item);
  if (!lido) return null;
  // Arredonda a sobra da conta em binário: 7,1 mil é 7100, e não 7099,999.
  const comparavel = item.fator === null ? null : Number((lido.valor * item.fator).toPrecision(12));
  return { valor: texto.trim(), operador: lido.operador, comparavel };
}

/** Faixa impressa para os dois sexos é longa: mostra só a que vale para a pessoa, na escala do laudo. */
function textoDaFaixa(item, sexo) {
  if (!item.referencia) return 'Sem faixa no laudo';
  const rotulo = { feminino: 'Mulheres:', masculino: 'Homens:' }[sexo];
  const minha = rotulo && item.referencia.split('|').find(p => p.includes(rotulo));
  return `Faixa: ${(minha ? minha.replace(rotulo, '') : item.referencia).replace(/[[\]]/g, '').trim()}`;
}

'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const { readFileSync } = require('node:fs');
const { join } = require('node:path');
const { runInNewContext } = require('node:vm');

// A página carrega valores.js como script comum, para abrir sem servidor. Aqui ele roda do mesmo jeito.
const { lerValor, corrigir, textoDaFaixa } = runInNewContext(
  readFileSync(join(__dirname, '../../web/valores.js'), 'utf8') + '\n({ lerValor, corrigir, textoDaFaixa })');

const item = (codigo, fator = 1) => ({ codigo, fator });

for (const [texto, codigo, fator, valor] of [
  ['4,02', 'HEMACIAS', 1, 4.02],
  ['0.012', 'TSH', 1, 0.012],
  ['2.345', 'TSH', 1, 2.345],
  ['12.230', 'LEUCOCITOS', 1, 12230],
  ['7.250', 'LEUCOCITOS', 1000, 7.25],
  ['1.250', 'TRIGLICERIDES', 1, 1250],
  ['1.245.000', 'PLAQUETAS', 1, 1245000],
]) test(texto + ' em ' + codigo + ' vale ' + valor, () => assert.equal(lerValor(texto, item(codigo, fator)).valor, valor));

test('guarda o sinal', () => {
  assert.equal(lerValor('inferior a 0,01', item('TSH')).operador, '<');
  assert.equal(lerValor('> 100', item('TSH')).operador, '>');
});

for (const texto of ['', 'abc', '4,0,2', '12 13', '-5']) test('recusa "' + texto + '"', () => assert.equal(lerValor(texto, item('TSH')), null));

test('a correção mantém a escala, mesmo quando o valor lido era zero', () => {
  assert.equal(corrigir({ codigo: 'LEUCOCITOS', fator: 1000, valor: '0', comparavel: 0 }, '7,1').comparavel, 7100);
});

test('unidade sem conversão continua fora do gráfico', () => assert.equal(corrigir(item('GLICOSE', null), '5,1').comparavel, null));

test('mostra a faixa do sexo da pessoa', () => {
  const faixas = { referencia: 'Mulheres: 12,0 a 15,5 | Homens: 13,5 a 17,5' };
  assert.equal(textoDaFaixa(faixas, 'feminino'), 'Faixa: 12,0 a 15,5');
  assert.equal(textoDaFaixa(faixas, 'masculino'), 'Faixa: 13,5 a 17,5');
  assert.equal(textoDaFaixa({ referencia: 'Adultos: 1 a 2 | Crianças: 3 a 4' }, 'feminino'), 'Faixa: Adultos: 1 a 2 | Crianças: 3 a 4');
});

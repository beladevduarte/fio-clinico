# Fio Clínico

Exames de um lado, consultas do outro, pedidos que ninguém lembra se foram feitos. O Fio Clínico vai juntar tudo numa linha do tempo e mostrar de qual laudo, página e linha saiu cada valor.

Não dá diagnóstico, não interpreta resultados e não substitui atendimento médico. **Todos os dados deste repositório são fictícios.**

## Em que ponto está

| Etapa | Situação |
| --- | --- |
| Laudos fictícios com gabarito | Pronto |
| Leitura dos laudos, com acerto medido por campo | Pronta para os formatos conhecidos, insuficiente nos inéditos |
| API, banco e revisão dos valores lidos | Planejado |
| Linha do tempo, pedidos pendentes e resumo para a consulta | Planejado |

O projeto começa pelos laudos porque, sem gabarito, não há como saber se a leitura funciona. Laudo de verdade não pode ir para um repositório público, nem sem o nome da pessoa.

## Quanto a leitura acerta

O leitor usa regras, sem IA: procura nomes de exames conhecidos e, perto de cada um, o resultado, a unidade e a referência. Ele não sabe de que laboratório o laudo é e não usa nada do gerador. Quando algo não fecha, marca o valor como duvidoso e diz o motivo. Nenhum valor deve virar dado sem uma pessoa confirmar.

**Formatos conhecidos**, que existiam enquanto o leitor era escrito:

<!-- conhecidos:inicio -->
| Formato | Exames | Não encontrados | Valor | Unidade | Referência | Posição | Erros com aviso | Erros sem aviso |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `aurora` | 102 | 0 | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 |
| `baoba` | 113 | 0 | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 |
| `cais` | 105 | 0 | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 |
| `duna` | 113 | 0 | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 |
| `estuario` | 104 | 0 | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 |
| **Total** | 537 | 0 | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 |
<!-- conhecidos:fim -->

**Formatos inéditos**, criados depois que o leitor ficou pronto. O leitor não foi ajustado a eles:

<!-- ineditos:inicio -->
| Formato | Exames | Não encontrados | Valor | Unidade | Referência | Posição | Erros com aviso | Erros sem aviso |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `foz` | 111 | 111 | 0,0% | 0,0% | 0,0% | 0,0% | 0 | 0 |
| `garoa` | 98 | 0 | 35,7% | 20,4% | 79,5% | 34,6% | 98 | 0 |
| `mangue` | 117 | 13 | 88,8% | 0,0% | 88,8% | 88,8% | 104 | 0 |
| **Total** | 326 | 124 | 42,6% | 6,1% | 55,8% | 42,3% | 202 | 0 |
<!-- ineditos:fim -->

A segunda tabela é a que mais se parece com receber o laudo de um laboratório novo. A primeira mostra só que as regras funcionam onde foram pensadas. Os inéditos têm autoria igual à do leitor, então um laudo real ainda pode ser mais difícil.

O que falhou nos inéditos:

- `foz`: material e método ficam entre o nome e o resultado, e o leitor desiste antes de chegar ao valor.
- `garoa`: a coluna do exame anterior vem antes da atual e a data está só no cabeçalho, então o leitor pega o valor antigo. Sem exame anterior, às vezes toma o limite da referência por resultado.
- `mangue`: a unidade fica junto do nome, e o leitor só procura ao lado do valor. Quando a referência é "até 190", ele às vezes junta o resultado a ela, como se fosse um intervalo, e perde o exame.

"Erros com aviso" são os que o leitor marcou como duvidosos. Exame não encontrado não gera aviso nenhum, por isso tem coluna própria. Valor, unidade, referência e posição contam sobre todos os exames do gabarito, inclusive os não encontrados.

Para medir de novo e atualizar as tabelas:

```bash
dotnet run --project src/FioClinico.Medicao -- README.md
```

## Os laudos

A pasta [`laudos/`](laudos) tem 50 PDFs, cada um com um JSON do que uma leitura perfeita devolveria. São 10 pessoas inventadas, cada uma com um laudo em cinco laboratórios inventados. Cada formato traz uma dificuldade diferente:

| Formato | O que complica a leitura |
| --- | --- |
| `aurora` | Tabela em colunas. É o caso simples |
| `baoba` | Um bloco por exame, com as faixas de mulheres e de homens juntas |
| `cais` | Letra de impressora antiga, pontos até o valor, ano com dois dígitos, várias páginas |
| `duna` | Resultado anterior ao lado do atual |
| `estuario` | Datas por extenso e contagens em milhares: 7.250 vira 7,25 |

Em [`laudos/ineditos/`](laudos/ineditos) há mais 30, de três formatos que servem só para a medição: `foz`, `garoa` e `mangue`.

O mesmo exame também muda de nome e de unidade entre eles, e alguns resultados vêm como "inferior a 0,01" em vez de um número.

### Gabarito

```json
{
  "codigo": "LEUCOCITOS",
  "nomeImpresso": "Leucócitos totais",
  "valorImpresso": "7,25",
  "operador": "=",
  "valor": 7.25,
  "unidade": "10³/µL",
  "referenciaImpressa": "de 4,00 até 11,00",
  "referenciaMinima": 4.00,
  "referenciaMaxima": 11.00,
  "pagina": 1,
  "caixa": { "x": 488.89, "y": 613.8, "largura": 19.46, "altura": 10 }
}
```

O trecho acima é um exemplo do formato. `caixa` é a posição do valor na página, em pontos, a partir do canto inferior esquerdo. Com ela dá para cobrar da leitura a origem do número, e não só o número.

### Como gerar

Precisa do [.NET 10](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/FioClinico.Laudos -- gerar laudos
dotnet run --project src/FioClinico.Laudos -- conferir laudos
dotnet test
```

## Decisões

- **Mesma entrada, mesmos bytes.** O gerador tem sorteio e escritor de PDF próprios, sem data de criação nem identificador aleatório. Por isso o CI consegue gerar tudo de novo e comparar.
- **Conferência por fora.** Os testes abrem os PDFs com o [PdfPig](https://github.com/UglyToad/PdfPig), que não participa da geração, e verificam se cada valor do gabarito está na posição indicada.
- **Documento real não entra.** O CI recusa PDF fora de `laudos/` e qualquer arquivo dentro dela que não tenha saído do gerador.
- **Medição com limite.** O CI falha se a leitura dos formatos conhecidos ficar abaixo de 95% em valor ou unidade, errar sem avisar ou deixar exame de fora, e também se as tabelas acima estiverem desatualizadas.
- **Valores coerentes.** VCM bate com hematócrito e hemácias, e o colesterol total bate com as frações.

## Limitações

- Acertar nestes laudos não prova acerto em laudos reais, que variam muito mais.
- Os PDFs têm texto selecionável. Foto e documento escaneado ainda não estão cobertos.
- As faixas de referência imitam o formato de um laudo e não servem para avaliar exame de ninguém.

## Licença

[MIT](LICENSE)

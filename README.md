# Fio Clínico

Exames de um lado, consultas do outro, pedidos que ninguém lembra se foram feitos. O Fio Clínico vai juntar tudo numa linha do tempo e mostrar de qual laudo, página e linha saiu cada valor.

Não dá diagnóstico, não interpreta resultados e não substitui atendimento médico. **Todos os dados deste repositório são fictícios.**

## Em que ponto está

| Etapa | Situação |
| --- | --- |
| Laudos fictícios com gabarito | Pronto |
| Leitura dos laudos, com acerto medido por campo | Meta de 95% atingida na última rodada de formatos novos. Falta testar com laudos reais |
| API, banco e revisão dos valores lidos | Planejado |
| Linha do tempo, evolução, revisão e resumo para a consulta | Telas prontas com dados fictícios, ainda sem API |
| Pedidos pendentes | Planejado |

O projeto começa pelos laudos porque, sem gabarito, não há como saber se a leitura funciona. Laudo de verdade não pode ir para um repositório público, nem sem o nome da pessoa.

## As telas

**[Abrir a demonstração](https://beladevduarte.github.io/fio-clinico/)**

![Tela de laudos: resultados de um lado e, do outro, a página do laudo com o valor marcado](web/previa.png)

Também funciona sem internet: baixe o repositório e abra [`web/index.html`](web/index.html) no navegador.

- **Laudos:** cada valor aparece ao lado da página de onde saiu, com o trecho marcado.
- **Evolução:** o mesmo exame ao longo do tempo, com a faixa que cada laboratório imprimiu e as contagens na mesma escala.
- **Revisão:** a pessoa confere ou corrige cada valor lido. Só depois disso o laudo entra no histórico.
- **Consulta:** resumo com as perguntas, os exames escolhidos e a faixa de cada laudo, para imprimir.

Os valores vêm do leitor, não do gabarito. A página não grava nada e não busca nada fora da pasta: ao recarregar, a revisão recomeça.

"Acima" e "abaixo" comparam o valor com a faixa impressa no próprio laudo. Não dizem se o resultado é grave nem o que fazer.

As cores dos grupos são as das tampas dos tubos de coleta: roxa, cinza e amarela.

## Quanto a leitura acerta

O leitor usa regras, sem IA: procura nomes de exames conhecidos e, perto de cada um, o resultado, a unidade e a referência. Ele não sabe de que laboratório o laudo é e não usa nada do gerador. Quando algo não fecha, marca o valor como duvidoso e diz o motivo. Quando acha um exame sem resultado, ou uma linha com cara de resultado de um exame que não conhece, avisa também. Nenhum valor deve virar dado sem uma pessoa confirmar.

### Com formatos que o leitor nunca viu

É a medida que importa, porque é a situação de quem recebe um laudo de um laboratório novo. A cada rodada, o leitor é congelado em commit, três formatos novos são criados e a primeira medição é registrada antes de qualquer ajuste:

| Primeiro contato | Exames | Valor | Unidade | Referência | Não encontrados | Falhas sem aviso |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Rodada 2: `foz`, `garoa`, `mangue` | 326 | 42,6% | 6,1% | 55,8% | 124 | 124 |
| Rodada 3: `horizonte`, `itapua`, `jequitiba` | 291 | 87,6% | 87,6% | 65,9% | 36 | 49 |
| Rodada 4: `litoral`, `mirante`, `nascente` | 294 | 83,3% | 83,3% | 86,7% | 39 | 39 |
| Rodada 5: `olinda`, `paineira`, `quixaba` | 315 | 100,0% | 100,0% | 67,9% | 0 | 0 |

A meta é 95% em valor e unidade, sem nenhuma falha calada. A rodada 5 foi a primeira a atingir, depois de uma rodada 4 pior que a anterior. **Uma rodada boa não encerra o assunto:** quem criou os formatos também escreveu o leitor, e um laudo real pode ser mais difícil do que esses números sugerem. A referência ainda falha quando o laudo a escreve de um jeito novo, mas nesse caso o valor vem marcado como duvidoso.

O que cada rodada ensinou:

- **Rodada 2.** O leitor desistia quando o resultado ficava algumas linhas abaixo do nome, pegava o valor antigo quando a coluna anterior vinha primeiro e só procurava a unidade ao lado do número. Exame não encontrado sumia sem aviso.
- **Rodada 3.** Em "H: / M:", o M é de mulheres, e o leitor entendia masculino. Exame com a referência antes do resultado podia ficar com a faixa do exame de baixo. "Acima de 18 anos" era lido como limite.
- **Rodada 4.** "Dosagem de creatinina" não era reconhecido como creatinina, e o exame sumia sem aviso. Nos leucócitos, o "100 %" que vem antes da contagem era lido como resultado.
- **Rodada 5.** Mínimo e máximo em colunas separadas não eram entendidos como faixa. Data com ponto, como 09.10.2025, não era lida, e a medição não mostrava isso: a tabela abaixo ganhou a coluna da data.

Uma revisão do código encontrou erros sem aviso que nenhuma rodada mostrava, porque nenhum formato fictício trazia esses casos: TSH `0.012` lido como 12, "Creatinina (urina)" lida como a do sangue, "Glicose 120 min" lida como a de jejum e o sexo do paciente tirado da tabela de referência. Foram corrigidos e viraram testes em [`ErrosCaladosTests.cs`](tests/FioClinico.Leitura.Tests/ErrosCaladosTests.cs). Eles não mudam a tabela acima: o próximo primeiro contato só será medido na rodada 6.

### Com os formatos que ele já conhece

Os defeitos acima foram corrigidos, e estes mesmos formatos hoje servem para impedir que voltem. Esta tabela não prova que a leitura funciona em outros laudos:

<!-- acerto:inicio -->
| Formato | Exames | Valor | Unidade | Referência | Posição | Data da coleta | Não encontrados | Errados | Sem aviso | Avisos à toa |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| `aurora` | 102 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `baoba` | 113 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `cais` | 105 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `duna` | 113 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `estuario` | 104 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `foz` | 111 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `garoa` | 98 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `horizonte` | 95 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `itapua` | 89 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `jequitiba` | 107 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `litoral` | 98 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `mangue` | 117 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `mirante` | 97 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `nascente` | 99 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `olinda` | 101 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `paineira` | 102 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| `quixaba` | 112 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
| **Total** | 1763 | 100,0% | 100,0% | 100,0% | 100,0% | 100,0% | 0 | 0 | 0 | 0 |
<!-- acerto:fim -->

"Sem aviso" soma os valores errados que o leitor deu como certos e os exames que ele deixou de fora sem dizer. "Avisos à toa" são dúvidas sobre algo que estava certo. Valor, unidade, referência e posição contam sobre todos os exames do gabarito, inclusive os não encontrados.

Para medir de novo e atualizar a tabela:

```bash
dotnet run --project src/FioClinico.Medicao -- README.md
```

## Testar com os seus laudos, sem tirá-los da sua máquina

Coloque os PDFs numa pasta fora do repositório e rode:

```bash
dotnet run --project src/FioClinico.Conferencia -- "caminho/da/pasta"
```

O comando não usa a rede e não grava nada. Ele mostra só contagens: quantos resultados leu, quantos ficaram em dúvida e por quê, quantas linhas não entendeu. Nome de arquivo, de pessoa e de exame, datas e valores não aparecem, então esse resumo pode ir numa issue.

Para comparar com o PDF, `--ver 1` mostra na tela o que foi lido no laudo 1. **Essa saída tem dados pessoais e não deve ser copiada para lugar nenhum.**

As contagens não dizem se um valor está certo. Isso só a comparação com o PDF mostra.

## Os laudos

A pasta [`laudos/`](laudos) tem 50 PDFs, cada um com um JSON do que uma leitura perfeita devolveria. São 10 pessoas inventadas, cada uma com um laudo em cinco laboratórios inventados. Cada formato traz uma dificuldade diferente:

| Formato | O que complica a leitura |
| --- | --- |
| `aurora` | Tabela em colunas. É o caso simples |
| `baoba` | Um bloco por exame, com as faixas de mulheres e de homens juntas |
| `cais` | Letra de impressora antiga, pontos até o valor, ano com dois dígitos, várias páginas |
| `duna` | Resultado anterior ao lado do atual |
| `estuario` | Datas por extenso e contagens em milhares: 7.250 vira 7,25 |

Nas pastas [`rodada-2`](laudos/rodada-2), [`rodada-3`](laudos/rodada-3), [`rodada-4`](laudos/rodada-4) e [`rodada-5`](laudos/rodada-5) há mais 120, de doze formatos:

| Formato | O que complica a leitura |
| --- | --- |
| `foz` | Material e método entre o nome e o resultado |
| `garoa` | Coluna do resultado anterior antes da atual, com a data só no cabeçalho |
| `mangue` | Unidade junto do nome e asterisco nos valores alterados |
| `horizonte` | Dois exames lado a lado, em cartões |
| `itapua` | Resultado na última coluna, siglas no lugar dos nomes, faixas "H:" e "M:" |
| `jequitiba` | Ponto decimal, faixa por idade e histórico abaixo de cada exame |
| `litoral` | Referência em categorias: desejável, limítrofe, alto |
| `mirante` | Leucócitos com "100 %" antes da contagem e unidade no fim da linha |
| `nascente` | "Dosagem de" antes do nome e resultados anteriores abaixo do atual |
| `olinda` | Mínimo e máximo em colunas separadas |
| `paineira` | Coluna do método antes do resultado e datas com ponto |
| `quixaba` | Texto corrido, sem colunas, com sigla entre parênteses |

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
node --test tests/web/*.test.js
```

## Decisões

- **Mesma entrada, mesmos bytes.** O gerador tem sorteio e escritor de PDF próprios, sem data de criação nem identificador aleatório. Por isso o CI consegue gerar tudo de novo e comparar.
- **Conferência por fora.** Os testes abrem os PDFs com o [PdfPig](https://github.com/UglyToad/PdfPig), que não participa da geração, e verificam se cada valor do gabarito está na posição indicada.
- **Documento real não entra.** O CI recusa PDF, imagem, planilha e arquivo compactado fora dos lugares conhecidos e qualquer arquivo dentro dela que não tenha saído do gerador.
- **Medição com limite.** O CI falha se qualquer formato conhecido ficar abaixo de 95% em valor ou unidade ou tiver falha sem aviso, e também se a tabela estiver desatualizada.
- **Valores coerentes.** VCM bate com hematócrito e hemácias, e o colesterol total bate com as frações.

## Limitações

- Acertar nestes laudos não prova acerto em laudos reais, que variam muito mais.
- Os PDFs têm texto selecionável. Foto e documento escaneado ainda não estão cobertos.
- A revisão corrige o valor, mas ainda não a unidade nem a faixa de referência lidas.
- As faixas de referência imitam o formato de um laudo e não servem para avaliar exame de ninguém.

## Licença

Todos os direitos reservados. O código está público para leitura e avaliação; para reutilizar, peça autorização. Veja o arquivo [LICENSE](LICENSE).

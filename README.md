# Fio Clínico

Exames de um lado, consultas do outro, pedidos que ninguém lembra se foram feitos. O Fio Clínico vai juntar tudo numa linha do tempo e mostrar de qual laudo, página e linha saiu cada valor.

Não dá diagnóstico, não interpreta resultados e não substitui atendimento médico. **Todos os dados deste repositório são fictícios.**

## Em que ponto está

| Etapa | Situação |
| --- | --- |
| Laudos fictícios com gabarito | Pronto |
| Leitura dos laudos, com acerto medido por campo | Próxima etapa |
| API, banco e revisão dos valores lidos | Planejado |
| Linha do tempo, pedidos pendentes e resumo para a consulta | Planejado |

O projeto começa pelos laudos porque, sem gabarito, não há como saber se a leitura funciona. Laudo de verdade não pode ir para um repositório público, nem sem o nome da pessoa.

## Os laudos

A pasta [`laudos/`](laudos) tem 50 PDFs, cada um com um JSON do que uma leitura perfeita devolveria. São 10 pessoas inventadas, cada uma com um laudo em cinco laboratórios inventados. Cada formato traz uma dificuldade diferente:

| Formato | O que complica a leitura |
| --- | --- |
| `aurora` | Tabela em colunas. É o caso simples |
| `baoba` | Um bloco por exame, com as faixas de mulheres e de homens juntas |
| `cais` | Letra de impressora antiga, pontos até o valor, ano com dois dígitos, várias páginas |
| `duna` | Resultado anterior ao lado do atual |
| `estuario` | Datas por extenso e contagens em milhares: 7.250 vira 7,25 |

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
- **Valores coerentes.** VCM bate com hematócrito e hemácias, e o colesterol total bate com as frações.

## Limitações

- Acertar nestes laudos não prova acerto em laudos reais, que variam muito mais.
- Os PDFs têm texto selecionável. Foto e documento escaneado ainda não estão cobertos.
- As faixas de referência imitam o formato de um laudo e não servem para avaliar exame de ninguém.

## Licença

[MIT](LICENSE)

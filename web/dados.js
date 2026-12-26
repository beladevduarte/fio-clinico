// Gerado por FioClinico.Demonstracao a partir dos laudos fictícios. Não edite.
const LAUDOS = [
  {
    "id": "p04-1-estuario",
    "coleta": "2024-02-09",
    "emissao": "2024-02-11",
    "nascimento": "1950-01-15",
    "sexo": "masculino",
    "itens": [
      {
        "codigo": "HEMACIAS",
        "impresso": "Hemácias",
        "valor": "4,23",
        "operador": "=",
        "unidade": "milhões/µL",
        "referencia": "de 4,30 até 5,70",
        "fator": 1,
        "comparavel": 4.23,
        "minimo": 4.30,
        "maximo": 5.70,
        "pagina": 1,
        "caixa": [
          481.19,
          687.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMOGLOBINA",
        "impresso": "Hemoglobina",
        "valor": "13,7",
        "operador": "=",
        "unidade": "g/dL",
        "referencia": "de 13,5 até 17,5",
        "fator": 1,
        "comparavel": 13.7,
        "minimo": 13.5,
        "maximo": 17.5,
        "pagina": 1,
        "caixa": [
          510.08,
          657.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMATOCRITO",
        "impresso": "Hematócrito",
        "valor": "40,4",
        "operador": "=",
        "unidade": "%",
        "referencia": "de 39,0 até 50,0",
        "fator": 1,
        "comparavel": 40.4,
        "minimo": 39.0,
        "maximo": 50.0,
        "pagina": 1,
        "caixa": [
          520.65,
          627.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "VCM",
        "impresso": "VCM",
        "valor": "95,5",
        "operador": "=",
        "unidade": "fL",
        "referencia": "de 80,0 até 100,0",
        "fator": 1,
        "comparavel": 95.5,
        "minimo": 80.0,
        "maximo": 100.0,
        "pagina": 1,
        "caixa": [
          521.2,
          597.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "LEUCOCITOS",
        "impresso": "Leucócitos totais",
        "valor": "6,76",
        "operador": "=",
        "unidade": "10³/µL",
        "referencia": "de 4,00 até 11,00",
        "fator": 1000,
        "comparavel": 6760.00,
        "minimo": 4000.00,
        "maximo": 11000.00,
        "pagina": 1,
        "caixa": [
          501.19,
          567.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "PLAQUETAS",
        "impresso": "Plaquetas",
        "valor": "168",
        "operador": "=",
        "unidade": "10³/µL",
        "referencia": "de 150 até 450",
        "fator": 1000,
        "comparavel": 168000,
        "minimo": 150000,
        "maximo": 450000,
        "pagina": 1,
        "caixa": [
          503.97,
          537.8,
          16.68,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "GLICOSE",
        "impresso": "Glicose",
        "valor": "80",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "de 70 até 99",
        "fator": 1,
        "comparavel": 80,
        "minimo": 70,
        "maximo": 99,
        "pagina": 1,
        "caixa": [
          510.09,
          481.8,
          11.12,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_TOTAL",
        "impresso": "Colesterol total",
        "valor": "169",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "menor que 190",
        "fator": 1,
        "comparavel": 169,
        "minimo": null,
        "maximo": 190,
        "pagina": 1,
        "caixa": [
          504.53,
          425.8,
          16.68,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_HDL",
        "impresso": "Colesterol HDL",
        "valor": "41",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "maior que 40",
        "fator": 1,
        "comparavel": 41,
        "minimo": 40,
        "maximo": null,
        "pagina": 1,
        "caixa": [
          510.09,
          395.8,
          11.12,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_LDL",
        "impresso": "Colesterol LDL",
        "valor": "96",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "menor que 130",
        "fator": 1,
        "comparavel": 96,
        "minimo": null,
        "maximo": 130,
        "pagina": 1,
        "caixa": [
          510.09,
          365.8,
          11.12,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "TRIGLICERIDES",
        "impresso": "Triglicérides",
        "valor": "160",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "menor que 150",
        "fator": 1,
        "comparavel": 160,
        "minimo": null,
        "maximo": 150,
        "pagina": 1,
        "caixa": [
          504.53,
          335.8,
          16.68,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "TSH",
        "impresso": "TSH",
        "valor": "0,60",
        "operador": "=",
        "unidade": "µUI/mL",
        "referencia": "de 0,40 até 4,50",
        "fator": 1,
        "comparavel": 0.60,
        "minimo": 0.40,
        "maximo": 4.50,
        "pagina": 1,
        "caixa": [
          497.31,
          279.8,
          19.46,
          10
        ],
        "duvidas": []
      }
    ],
    "naoLidos": []
  },
  {
    "id": "p04-2-aurora",
    "coleta": "2024-07-26",
    "emissao": "2024-07-28",
    "nascimento": "1950-01-15",
    "sexo": "masculino",
    "itens": [
      {
        "codigo": "HEMACIAS",
        "impresso": "Hemácias",
        "valor": "4,08",
        "operador": "=",
        "unidade": "milhões/mm³",
        "referencia": "4,30 a 5,70",
        "fator": 1,
        "comparavel": 4.08,
        "minimo": 4.30,
        "maximo": 5.70,
        "pagina": 1,
        "caixa": [
          272.49,
          659.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMOGLOBINA",
        "impresso": "Hemoglobina",
        "valor": "12,6",
        "operador": "=",
        "unidade": "g/dL",
        "referencia": "13,5 a 17,5",
        "fator": 1,
        "comparavel": 12.6,
        "minimo": 13.5,
        "maximo": 17.5,
        "pagina": 1,
        "caixa": [
          272.49,
          644.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMATOCRITO",
        "impresso": "Hematócrito",
        "valor": "37,9",
        "operador": "=",
        "unidade": "%",
        "referencia": "39,0 a 50,0",
        "fator": 1,
        "comparavel": 37.9,
        "minimo": 39.0,
        "maximo": 50.0,
        "pagina": 1,
        "caixa": [
          272.49,
          629.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "VCM",
        "impresso": "VCM",
        "valor": "92,9",
        "operador": "=",
        "unidade": "fL",
        "referencia": "80,0 a 100,0",
        "fator": 1,
        "comparavel": 92.9,
        "minimo": 80.0,
        "maximo": 100.0,
        "pagina": 1,
        "caixa": [
          272.49,
          614.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "LEUCOCITOS",
        "impresso": "Leucócitos",
        "valor": "9.170",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "4.000 a 11.000",
        "fator": 1,
        "comparavel": 9170,
        "minimo": 4000,
        "maximo": 11000,
        "pagina": 1,
        "caixa": [
          267.48,
          599.02,
          22.52,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "PLAQUETAS",
        "impresso": "Plaquetas",
        "valor": "405.000",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "150.000 a 450.000",
        "fator": 1,
        "comparavel": 405000,
        "minimo": 150000,
        "maximo": 450000,
        "pagina": 1,
        "caixa": [
          257.47,
          584.02,
          32.53,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "GLICOSE",
        "impresso": "Glicose",
        "valor": "67",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "70 a 99",
        "fator": 1,
        "comparavel": 67,
        "minimo": 70,
        "maximo": 99,
        "pagina": 1,
        "caixa": [
          279.99,
          518.02,
          10.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "TSH",
        "impresso": "TSH",
        "valor": "0,94",
        "operador": "=",
        "unidade": "µUI/mL",
        "referencia": "0,40 a 4,50",
        "fator": 1,
        "comparavel": 0.94,
        "minimo": 0.40,
        "maximo": 4.50,
        "pagina": 1,
        "caixa": [
          272.49,
          452.02,
          17.51,
          9
        ],
        "duvidas": []
      }
    ],
    "naoLidos": []
  },
  {
    "id": "p04-3-baoba",
    "coleta": "2024-12-22",
    "emissao": "2024-12-26",
    "nascimento": "1950-01-15",
    "sexo": "masculino",
    "itens": [
      {
        "codigo": "HEMACIAS",
        "impresso": "ERITRÓCITOS",
        "valor": "5,10",
        "operador": "=",
        "unidade": "milhões/mm³",
        "referencia": "Mulheres: 3,90 a 5,00 | Homens: 4,30 a 5,70",
        "fator": 1,
        "comparavel": 5.10,
        "minimo": 4.30,
        "maximo": 5.70,
        "pagina": 1,
        "caixa": [
          102,
          700.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMOGLOBINA",
        "impresso": "HEMOGLOBINA",
        "valor": "17,2",
        "operador": "=",
        "unidade": "g/dL",
        "referencia": "Mulheres: 12,0 a 15,5 | Homens: 13,5 a 17,5",
        "fator": 1,
        "comparavel": 17.2,
        "minimo": 13.5,
        "maximo": 17.5,
        "pagina": 1,
        "caixa": [
          102,
          660.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMATOCRITO",
        "impresso": "HEMATÓCRITO",
        "valor": "51,7",
        "operador": "=",
        "unidade": "%",
        "referencia": "Mulheres: 35,0 a 45,0 | Homens: 39,0 a 50,0",
        "fator": 1,
        "comparavel": 51.7,
        "minimo": 39.0,
        "maximo": 50.0,
        "pagina": 1,
        "caixa": [
          102,
          620.8,
          19.46,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "VCM",
        "impresso": "VCM",
        "valor": "101,4",
        "operador": "=",
        "unidade": "fL",
        "referencia": "80,0 a 100,0",
        "fator": 1,
        "comparavel": 101.4,
        "minimo": 80.0,
        "maximo": 100.0,
        "pagina": 1,
        "caixa": [
          102,
          580.8,
          25.02,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "LEUCOCITOS",
        "impresso": "LEUCÓCITOS",
        "valor": "9.100",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "4.000 a 11.000",
        "fator": 1,
        "comparavel": 9100,
        "minimo": 4000,
        "maximo": 11000,
        "pagina": 1,
        "caixa": [
          102,
          540.8,
          25.02,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "PLAQUETAS",
        "impresso": "PLAQUETAS",
        "valor": "134.000",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "150.000 a 450.000",
        "fator": 1,
        "comparavel": 134000,
        "minimo": 150000,
        "maximo": 450000,
        "pagina": 1,
        "caixa": [
          102,
          500.8,
          36.14,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "GLICOSE",
        "impresso": "GLICEMIA EM JEJUM",
        "valor": "66",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "70 a 99",
        "fator": 1,
        "comparavel": 66,
        "minimo": 70,
        "maximo": 99,
        "pagina": 1,
        "caixa": [
          102,
          460.8,
          11.12,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_TOTAL",
        "impresso": "COLESTEROL TOTAL",
        "valor": "203",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "inferior a 190",
        "fator": 1,
        "comparavel": 203,
        "minimo": null,
        "maximo": 190,
        "pagina": 1,
        "caixa": [
          102,
          420.8,
          16.68,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_HDL",
        "impresso": "COLESTEROL HDL",
        "valor": "75",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "superior a 40",
        "fator": 1,
        "comparavel": 75,
        "minimo": 40,
        "maximo": null,
        "pagina": 1,
        "caixa": [
          102,
          380.8,
          11.12,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_LDL",
        "impresso": "COLESTEROL LDL",
        "valor": "84",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "inferior a 130",
        "fator": 1,
        "comparavel": 84,
        "minimo": null,
        "maximo": 130,
        "pagina": 1,
        "caixa": [
          102,
          340.8,
          11.12,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "TRIGLICERIDES",
        "impresso": "TRIGLICÉRIDES",
        "valor": "220",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "inferior a 150",
        "fator": 1,
        "comparavel": 220,
        "minimo": null,
        "maximo": 150,
        "pagina": 1,
        "caixa": [
          102,
          300.8,
          16.68,
          10
        ],
        "duvidas": []
      },
      {
        "codigo": "CREATININA",
        "impresso": "CREATININA",
        "valor": "0,68",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "Mulheres: 0,50 a 1,10 | Homens: 0,70 a 1,30",
        "fator": 1,
        "comparavel": 0.68,
        "minimo": 0.70,
        "maximo": 1.30,
        "pagina": 1,
        "caixa": [
          102,
          260.8,
          19.46,
          10
        ],
        "duvidas": []
      }
    ],
    "naoLidos": []
  },
  {
    "id": "p04-4-cais",
    "coleta": "2025-06-15",
    "emissao": "2025-06-18",
    "nascimento": "1950-01-15",
    "sexo": "masculino",
    "itens": [
      {
        "codigo": "HEMACIAS",
        "impresso": "Hemácias",
        "valor": "5,19",
        "operador": "=",
        "unidade": "milhões/mm³",
        "referencia": "4,30 - 5,70",
        "fator": 1,
        "comparavel": 5.19,
        "minimo": 4.30,
        "maximo": 5.70,
        "pagina": 1,
        "caixa": [
          204,
          660.02,
          21.6,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMOGLOBINA",
        "impresso": "Hemoglobina",
        "valor": "16,4",
        "operador": "=",
        "unidade": "g/dL",
        "referencia": "13,5 - 17,5",
        "fator": 1,
        "comparavel": 16.4,
        "minimo": 13.5,
        "maximo": 17.5,
        "pagina": 1,
        "caixa": [
          204,
          644.02,
          21.6,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMATOCRITO",
        "impresso": "Hematócrito",
        "valor": "49,2",
        "operador": "=",
        "unidade": "%",
        "referencia": "39,0 - 50,0",
        "fator": 1,
        "comparavel": 49.2,
        "minimo": 39.0,
        "maximo": 50.0,
        "pagina": 1,
        "caixa": [
          204,
          628.02,
          21.6,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "VCM",
        "impresso": "Volume corpuscular médio",
        "valor": "94,8",
        "operador": "=",
        "unidade": "fL",
        "referencia": "80,0 - 100,0",
        "fator": 1,
        "comparavel": 94.8,
        "minimo": 80.0,
        "maximo": 100.0,
        "pagina": 1,
        "caixa": [
          204,
          612.02,
          21.6,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "LEUCOCITOS",
        "impresso": "Leucócitos",
        "valor": "6.830",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "4.000 - 11.000",
        "fator": 1,
        "comparavel": 6830,
        "minimo": 4000,
        "maximo": 11000,
        "pagina": 1,
        "caixa": [
          204,
          596.02,
          27,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "PLAQUETAS",
        "impresso": "Plaquetas",
        "valor": "233.000",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "150.000 - 450.000",
        "fator": 1,
        "comparavel": 233000,
        "minimo": 150000,
        "maximo": 450000,
        "pagina": 1,
        "caixa": [
          204,
          580.02,
          37.8,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "GLICOSE",
        "impresso": "Glicose",
        "valor": "98",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "70 - 99",
        "fator": 1,
        "comparavel": 98,
        "minimo": 70,
        "maximo": 99,
        "pagina": 2,
        "caixa": [
          204,
          660.02,
          10.8,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_TOTAL",
        "impresso": "Colesterol total",
        "valor": "173",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "< 190",
        "fator": 1,
        "comparavel": 173,
        "minimo": null,
        "maximo": 190,
        "pagina": 3,
        "caixa": [
          204,
          660.02,
          16.2,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_HDL",
        "impresso": "HDL-Colesterol",
        "valor": "55",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "> 40",
        "fator": 1,
        "comparavel": 55,
        "minimo": 40,
        "maximo": null,
        "pagina": 3,
        "caixa": [
          204,
          644.02,
          10.8,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_LDL",
        "impresso": "LDL-Colesterol",
        "valor": "106",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "< 130",
        "fator": 1,
        "comparavel": 106,
        "minimo": null,
        "maximo": 130,
        "pagina": 3,
        "caixa": [
          204,
          628.02,
          16.2,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "TRIGLICERIDES",
        "impresso": "Triglicerídeos",
        "valor": "60",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "< 150",
        "fator": 1,
        "comparavel": 60,
        "minimo": null,
        "maximo": 150,
        "pagina": 3,
        "caixa": [
          204,
          612.02,
          10.8,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "CREATININA",
        "impresso": "Creatinina",
        "valor": "1,28",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "0,70 - 1,30",
        "fator": 1,
        "comparavel": 1.28,
        "minimo": 0.70,
        "maximo": 1.30,
        "pagina": 4,
        "caixa": [
          204,
          660.02,
          21.6,
          9
        ],
        "duvidas": []
      }
    ],
    "naoLidos": []
  },
  {
    "id": "p04-5-duna",
    "coleta": "2025-10-09",
    "emissao": "2025-10-10",
    "nascimento": "1950-01-15",
    "sexo": "masculino",
    "itens": [
      {
        "codigo": "HEMACIAS",
        "impresso": "Hemácias",
        "valor": "4,02",
        "operador": "=",
        "unidade": "milhões/mm³",
        "referencia": "4,30 a 5,70",
        "fator": 1,
        "comparavel": 4.02,
        "minimo": 4.30,
        "maximo": 5.70,
        "pagina": 1,
        "caixa": [
          222.49,
          672.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMOGLOBINA",
        "impresso": "Hemoglobina",
        "valor": "12,7",
        "operador": "=",
        "unidade": "g/dL",
        "referencia": "13,5 a 17,5",
        "fator": 1,
        "comparavel": 12.7,
        "minimo": 13.5,
        "maximo": 17.5,
        "pagina": 1,
        "caixa": [
          222.49,
          657.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "HEMATOCRITO",
        "impresso": "Hematócrito",
        "valor": "37,6",
        "operador": "=",
        "unidade": "%",
        "referencia": "39,0 a 50,0",
        "fator": 1,
        "comparavel": 37.6,
        "minimo": 39.0,
        "maximo": 50.0,
        "pagina": 1,
        "caixa": [
          222.49,
          642.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "VCM",
        "impresso": "VCM",
        "valor": "93,5",
        "operador": "=",
        "unidade": "fL",
        "referencia": "80,0 a 100,0",
        "fator": 1,
        "comparavel": 93.5,
        "minimo": 80.0,
        "maximo": 100.0,
        "pagina": 1,
        "caixa": [
          222.49,
          627.02,
          17.51,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "LEUCOCITOS",
        "impresso": "Leucócitos",
        "valor": "12.230",
        "operador": "=",
        "unidade": "/mm³",
        "referencia": "4.000 a 11.000",
        "fator": 1,
        "comparavel": 12230,
        "minimo": 4000,
        "maximo": 11000,
        "pagina": 1,
        "caixa": [
          212.48,
          612.02,
          27.52,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "PLAQUETAS",
        "impresso": "Contagem de plaquetas",
        "valor": "213",
        "operador": "=",
        "unidade": "mil/mm³",
        "referencia": "150 a 450",
        "fator": 1000,
        "comparavel": 213000,
        "minimo": 150000,
        "maximo": 450000,
        "pagina": 1,
        "caixa": [
          224.99,
          597.02,
          15.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "GLICOSE",
        "impresso": "Glicose",
        "valor": "71",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "70 a 99",
        "fator": 1,
        "comparavel": 71,
        "minimo": 70,
        "maximo": 99,
        "pagina": 1,
        "caixa": [
          229.99,
          556.02,
          10.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_TOTAL",
        "impresso": "Colesterol total",
        "valor": "230",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "inferior a 190",
        "fator": 1,
        "comparavel": 230,
        "minimo": null,
        "maximo": 190,
        "pagina": 1,
        "caixa": [
          224.99,
          515.02,
          15.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_HDL",
        "impresso": "Colesterol HDL",
        "valor": "74",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "superior a 40",
        "fator": 1,
        "comparavel": 74,
        "minimo": 40,
        "maximo": null,
        "pagina": 1,
        "caixa": [
          229.99,
          500.02,
          10.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "COLESTEROL_LDL",
        "impresso": "Colesterol LDL",
        "valor": "143",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "inferior a 130",
        "fator": 1,
        "comparavel": 143,
        "minimo": null,
        "maximo": 130,
        "pagina": 1,
        "caixa": [
          224.99,
          485.02,
          15.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "TRIGLICERIDES",
        "impresso": "Triglicérides",
        "valor": "65",
        "operador": "=",
        "unidade": "mg/dL",
        "referencia": "inferior a 150",
        "fator": 1,
        "comparavel": 65,
        "minimo": null,
        "maximo": 150,
        "pagina": 1,
        "caixa": [
          229.99,
          470.02,
          10.01,
          9
        ],
        "duvidas": []
      },
      {
        "codigo": "TSH",
        "impresso": "TSH",
        "valor": "inferior a 0,01",
        "operador": "<",
        "unidade": "µUI/mL",
        "referencia": "0,40 a 4,50",
        "fator": 1,
        "comparavel": 0.01,
        "minimo": 0.40,
        "maximo": 4.50,
        "pagina": 1,
        "caixa": [
          181.47,
          429.02,
          58.53,
          9
        ],
        "duvidas": []
      }
    ],
    "naoLidos": []
  }
];

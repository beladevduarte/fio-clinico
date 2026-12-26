using System.Globalization;
using System.Text;
using FioClinico.Laudos;
using FioClinico.Leitura;
using FioClinico.Medicao;

// Uso: FioClinico.Medicao [README.md]. Com o arquivo, troca a tabela entre as marcas; sem ele, só mostra.
const string Abre = "<!-- acerto:inicio -->";
const string Fecha = "<!-- acerto:fim -->";
const int Minimo = 95;

Console.OutputEncoding = Encoding.UTF8;
var placares = Placares([.. Gerador.Rodadas.SelectMany(r => r.Laudos())]);
var tabela = Tabela(placares);
Console.WriteLine(tabela);

if (args is [var arquivo])
{
    var texto = File.ReadAllText(arquivo);
    var (inicio, fim) = (texto.IndexOf(Abre, StringComparison.Ordinal), texto.IndexOf(Fecha, StringComparison.Ordinal));
    if (inicio < 0 || fim < inicio)
    {
        Console.Error.WriteLine($"{arquivo} não tem as marcas {Abre} e {Fecha}.");
        return 2;
    }

    File.WriteAllText(arquivo, $"{texto[..(inicio + Abre.Length)]}\n{tabela}\n{texto[fim..]}");
}

// Uma rodada nova é medida antes de entrar aqui. Depois disso, nenhum formato pode piorar.
var piorou = placares.Where(p =>
    p.Valor * 100 < p.Exames * Minimo || p.Unidade * 100 < p.Exames * Minimo || p.Datas * 100 < p.Laudos * Minimo || p.ErrosSemAviso + p.FaltasSemAviso > 0).ToList();
foreach (var p in piorou) Console.Error.WriteLine($"{p.Formato}: abaixo de {Minimo}% em valor, unidade ou data, ou com falha sem aviso.");
return piorou.Count == 0 ? 0 : 1;

static List<Placar> Placares(IReadOnlyList<Laudo> laudos)
{
    var placares = laudos
        .GroupBy(l => l.Modelo.Id)
        .OrderBy(g => g.Key, StringComparer.Ordinal)
        .Select(g => Placar.Somar($"`{g.Key}`", [.. g.Select(Medir)]))
        .ToList();
    placares.Add(Placar.Somar("**Total**", [.. placares]));
    return placares;
}

static Placar Medir(Laudo laudo)
{
    var (pdf, gabarito) = laudo.Modelo.Montar(laudo);
    return Medidor.Medir(gabarito, Leitor.Ler(pdf.Salvar()));
}

static string Tabela(IEnumerable<Placar> placares)
{
    var linhas = new List<string>
    {
        "| Formato | Exames | Valor | Unidade | Referência | Posição | Data da coleta | Não encontrados | Errados | Sem aviso | Avisos à toa |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    };
    linhas.AddRange(placares.Select(p =>
        $"| {p.Formato} | {p.Exames} | {Porcento(p.Valor, p.Exames)} | {Porcento(p.Unidade, p.Exames)} | " +
        $"{Porcento(p.Referencia, p.Exames)} | {Porcento(p.Posicao, p.Exames)} | {Porcento(p.Datas, p.Laudos)} | {p.Exames - p.Achados} | " +
        $"{p.ErrosComAviso + p.ErrosSemAviso} | {p.ErrosSemAviso + p.FaltasSemAviso} | {p.AvisosAToa} |"));
    return string.Join('\n', linhas);
}

// Arredonda para baixo: 99,96% não pode aparecer como 100%.
static string Porcento(int certos, int total) =>
    (Math.Floor(certos * 1000m / total) / 10m).ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + "%";

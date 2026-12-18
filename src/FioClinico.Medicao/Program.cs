using System.Globalization;
using System.Text;
using FioClinico.Laudos;
using FioClinico.Leitura;
using FioClinico.Medicao;

// Uso: FioClinico.Medicao [README.md]. Com o arquivo, troca as tabelas entre as marcas; sem ele, só mostra.
Console.OutputEncoding = Encoding.UTF8;
var conhecidos = Placares([.. Gerador.Rodadas.SkipLast(1).SelectMany(r => r.Laudos())]);
var ineditos = Placares(Gerador.Rodadas[^1].Laudos());
var tabelas = new[] { ("conhecidos", Tabela(conhecidos)), ("ineditos", Tabela(ineditos)) };
foreach (var (nome, tabela) in tabelas) Console.WriteLine($"{nome}\n{tabela}\n");

if (args is [var arquivo])
{
    var texto = File.ReadAllText(arquivo);
    foreach (var (nome, tabela) in tabelas)
    {
        var (abre, fecha) = ($"<!-- {nome}:inicio -->", $"<!-- {nome}:fim -->");
        var (inicio, fim) = (texto.IndexOf(abre, StringComparison.Ordinal), texto.IndexOf(fecha, StringComparison.Ordinal));
        if (inicio < 0 || fim < inicio)
        {
            Console.Error.WriteLine($"{arquivo} não tem as marcas {abre} e {fecha}.");
            return 2;
        }

        texto = $"{texto[..(inicio + abre.Length)]}\n{tabela}\n{texto[fim..]}";
    }

    File.WriteAllText(arquivo, texto);
}

// O formato conhecido não pode piorar. O inédito fica fora do limite: ele existe para mostrar o que falta.
const int minimo = 95;
var total = conhecidos[^1];
if (total.Valor * 100 < total.Exames * minimo || total.Unidade * 100 < total.Exames * minimo || total.ErrosSemAviso > 0 || total.Achados < total.Exames)
{
    Console.Error.WriteLine($"A leitura dos formatos conhecidos ficou abaixo de {minimo}%, errou sem avisar ou deixou exame de fora.");
    return 1;
}

return 0;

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
        "| Formato | Exames | Valor | Unidade | Referência | Posição | Não encontrados | Errados | Sem aviso | Avisos à toa |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    };
    linhas.AddRange(placares.Select(p =>
        $"| {p.Formato} | {p.Exames} | {Porcento(p.Valor, p.Exames)} | {Porcento(p.Unidade, p.Exames)} | " +
        $"{Porcento(p.Referencia, p.Exames)} | {Porcento(p.Posicao, p.Exames)} | {p.Exames - p.Achados} | " +
        $"{p.ErrosComAviso + p.ErrosSemAviso} | {p.ErrosSemAviso + p.FaltasSemAviso} | {p.AvisosAToa} |"));
    return string.Join('\n', linhas);
}

// Arredonda para baixo: 99,96% não pode aparecer como 100%.
static string Porcento(int certos, int total) =>
    (Math.Floor(certos * 1000m / total) / 10m).ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + "%";

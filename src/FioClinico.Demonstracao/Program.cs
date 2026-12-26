using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using FioClinico.Demonstracao;
using FioClinico.Leitura;

// Uso: FioClinico.Demonstracao <pasta dos laudos> <dados.js>
// Lê os laudos fictícios de uma pessoa e grava o que as telas mostram. Os valores vêm do leitor, não do gabarito.
const string Pessoa = "p04";

if (args is not [var pasta, var destino])
{
    Console.Error.WriteLine("Uso: FioClinico.Demonstracao <pasta dos laudos> <dados.js>");
    return 2;
}

var laudos = Directory.EnumerateFiles(pasta, Pessoa + "-*.pdf").Order(StringComparer.Ordinal).Select(caminho =>
{
    var lido = Leitor.Ler(File.ReadAllBytes(caminho));
    return new
    {
        id = Path.GetFileNameWithoutExtension(caminho),
        coleta = lido.DataColeta,
        emissao = lido.DataEmissao,
        nascimento = lido.Nascimento,
        sexo = lido.Sexo,
        itens = lido.Itens.Select(i =>
        {
            var fator = Unidades.Fator(i.Codigo, i.Unidade);
            return new
            {
                codigo = i.Codigo,
                impresso = i.Nome,
                valor = i.ValorImpresso,
                operador = i.Operador,
                unidade = i.Unidade,
                referencia = i.Referencia,
                fator,
                comparavel = fator is null ? (decimal?)null : i.Valor * fator.Value,
                minimo = i.ReferenciaMinima * fator,
                maximo = i.ReferenciaMaxima * fator,
                pagina = i.Pagina,
                caixa = new[] { i.Posicao.X, i.Posicao.Y, i.Posicao.Largura, i.Posicao.Altura },
                duvidas = i.Duvidas,
            };
        }),
        naoLidos = lido.NaoLidos.Select(n => new { texto = n.Texto, pagina = n.Pagina, motivo = n.Motivo }),
    };
}).ToList();

if (laudos.Count == 0)
{
    Console.Error.WriteLine($"Não achei os laudos {Pessoa} em {pasta}.");
    return 1;
}

var json = JsonSerializer.Serialize(laudos, new JsonSerializerOptions
{
    WriteIndented = true,
    NewLine = "\n",
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
});
File.WriteAllText(destino, $"// Gerado por FioClinico.Demonstracao a partir dos laudos fictícios. Não edite.\nconst LAUDOS = {json};\n", new UTF8Encoding(false));
Console.WriteLine($"{laudos.Count} laudos gravados em {destino}");
return 0;

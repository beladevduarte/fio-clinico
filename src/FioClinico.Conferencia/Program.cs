using System.Text;
using FioClinico.Conferencia;

// Uso: FioClinico.Conferencia <pasta>            só contagens
//      FioClinico.Conferencia <pasta> --ver <n>  os dados do laudo n, na tela
// Não grava nada e não usa a rede.
Console.OutputEncoding = Encoding.UTF8;

int? ver = null;
if (args is [_, "--ver", var escolhido] && int.TryParse(escolhido, out var n)) ver = n;
else if (args is not [_]) return Erro("Uso: FioClinico.Conferencia <pasta> [--ver <número do laudo>]");

if (!Directory.Exists(args[0])) return Erro("Não achei essa pasta.");

var caminhos = Directory.EnumerateFiles(args[0])
    .Where(c => Path.GetExtension(c).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
    .Order(StringComparer.OrdinalIgnoreCase)
    .ToList();
if (caminhos.Count == 0) return Erro("Não há PDF nessa pasta. Subpastas não são lidas.");

if (EstaNumRepositorio(args[0]))
    Console.Error.WriteLine("Atenção: essa pasta fica dentro de um repositório Git. Guarde laudo real fora dele.\n");

if (ver is not { } numero)
{
    Relatorio.Resumir([.. caminhos.Select(Abrir)], Console.Out);
    return 0;
}

if (numero < 1 || numero > caminhos.Count) return Erro($"Escolha um laudo de 1 a {caminhos.Count}.");
Console.WriteLine($"{Path.GetFileName(caminhos[numero - 1])}: dados pessoais abaixo, não copie para lugar público.\n");
Relatorio.Detalhar(Abrir(caminhos[numero - 1]), Console.Out);
return 0;

static byte[]? Abrir(string caminho)
{
    try
    {
        return File.ReadAllBytes(caminho);
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
    {
        return null;
    }
}

static bool EstaNumRepositorio(string pasta)
{
    for (var d = new DirectoryInfo(pasta); d is not null; d = d.Parent)
    {
        if (Path.Exists(Path.Combine(d.FullName, ".git"))) return true;
    }

    return false;
}

static int Erro(string mensagem)
{
    Console.Error.WriteLine(mensagem);
    return 2;
}

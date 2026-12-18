using FioClinico.Laudos;

if (args is not [("gerar" or "conferir") and var comando, var pasta])
{
    Console.Error.WriteLine("Uso: FioClinico.Laudos <gerar|conferir> <pasta>");
    return 2;
}

if (comando == "gerar")
{
    Console.WriteLine($"{Conjunto.Gravar(pasta)} arquivos gravados em {pasta}");
    return 0;
}

var problemas = Conjunto.Conferir(pasta);
foreach (var problema in problemas) Console.Error.WriteLine(problema);
Console.WriteLine(problemas.Count == 0 ? "O conjunto confere com o gerador." : $"{problemas.Count} problema(s).");
return problemas.Count == 0 ? 0 : 1;

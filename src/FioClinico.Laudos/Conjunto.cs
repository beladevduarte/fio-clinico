namespace FioClinico.Laudos;

/// <summary>Grava o conjunto em disco e confere se a pasta tem exatamente o que o gerador produz.</summary>
public static class Conjunto
{
    public static int Gravar(string pasta)
    {
        foreach (var rodada in Gerador.Rodadas) Directory.CreateDirectory(Path.Combine(pasta, rodada.Pasta));
        var total = 0;
        foreach (var arquivo in Gerador.Arquivos())
        {
            File.WriteAllBytes(Path.Combine(pasta, arquivo.Nome), arquivo.Conteudo);
            total++;
        }

        return total;
    }

    /// <summary>
    /// Lista o que difere. Arquivo sobrando também é problema: é assim que um laudo de verdade,
    /// colocado na pasta por engano, é barrado.
    /// </summary>
    public static IReadOnlyList<string> Conferir(string pasta)
    {
        var problemas = new List<string>();
        var esperados = new HashSet<string>(StringComparer.Ordinal);
        foreach (var arquivo in Gerador.Arquivos())
        {
            esperados.Add(arquivo.Nome);
            var caminho = Path.Combine(pasta, arquivo.Nome);
            if (!File.Exists(caminho)) problemas.Add($"falta: {arquivo.Nome}");
            else if (!File.ReadAllBytes(caminho).AsSpan().SequenceEqual(arquivo.Conteudo)) problemas.Add($"diferente do gerado: {arquivo.Nome}");
        }

        if (Directory.Exists(pasta))
        {
            problemas.AddRange(Directory.EnumerateFiles(pasta, "*", SearchOption.AllDirectories)
                .Select(caminho => Path.GetRelativePath(pasta, caminho).Replace('\\', '/'))
                .Where(nome => !esperados.Contains(nome))
                .Order(StringComparer.Ordinal)
                .Select(nome => $"não saiu do gerador: {nome}"));
        }

        return problemas;
    }
}

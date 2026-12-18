using FioClinico.Leitura;

namespace FioClinico.Conferencia;

/// <summary>
/// Conta o que a leitura conseguiu em laudos que não podem sair da máquina da pessoa. O resumo não traz
/// nome de arquivo, de paciente ou de exame, nem valor: pode ser copiado para outra pessoa ver.
/// </summary>
public static class Relatorio
{
    public static void Resumir(IReadOnlyList<byte[]?> arquivos, TextWriter saida)
    {
        var lidos = arquivos.Select(Ler).ToList();
        for (var i = 0; i < lidos.Count; i++)
        {
            saida.WriteLine($"Laudo {i + 1}");
            if (Problema(lidos[i]) is { } problema)
            {
                saida.WriteLine($"  {problema}");
                continue;
            }

            var laudo = lidos[i]!;
            saida.WriteLine($"  resultados lidos ........ {laudo.Itens.Count}");
            saida.WriteLine($"    sem dúvida ............ {laudo.Itens.Count(x => x.Confianca == Confianca.Alta)}");
            saida.WriteLine($"    com dúvida ............ {laudo.Itens.Count(x => x.Confianca == Confianca.Baixa)}");
            saida.WriteLine($"  avisos de não lido ...... {laudo.NaoLidos.Count}");
            saida.WriteLine($"  data da coleta .......... {(laudo.DataColeta is null ? "não achei" : "achei")}");
            saida.WriteLine($"  sexo .................... {(laudo.Sexo is null ? "não achei" : "achei")}");
        }

        var bons = lidos.Where(l => Problema(l) is null).Select(l => l!).ToList();
        saida.WriteLine();
        saida.WriteLine($"Total: {lidos.Count} laudos, {bons.Count} com texto, {bons.Sum(l => l.Itens.Count)} resultados lidos");
        Motivos("Motivos de dúvida", bons.SelectMany(l => l.Itens).SelectMany(i => i.Duvidas), saida);
        Motivos("Motivos de aviso", bons.SelectMany(l => l.NaoLidos).Select(n => n.Motivo), saida);
    }

    /// <summary>Mostra os dados de um laudo, para a própria pessoa comparar com o PDF.</summary>
    public static void Detalhar(byte[]? arquivo, TextWriter saida)
    {
        var laudo = Ler(arquivo);
        if (Problema(laudo) is { } problema)
        {
            saida.WriteLine(problema);
            return;
        }

        saida.WriteLine($"Coleta: {laudo!.DataColeta?.ToString("dd/MM/yyyy") ?? "não achei"}");
        foreach (var i in laudo.Itens)
        {
            saida.WriteLine($"p. {i.Pagina}  {i.Nome}: {i.ValorImpresso} {i.Unidade}  [{i.Referencia?.ReplaceLineEndings(" ")}]");
            foreach (var duvida in i.Duvidas) saida.WriteLine($"      dúvida: {duvida}");
        }

        foreach (var n in laudo.NaoLidos) saida.WriteLine($"p. {n.Pagina}  não li: {n.Texto} ({n.Motivo})");
    }

    private static LaudoLido? Ler(byte[]? arquivo)
    {
        if (arquivo is null) return null;
        try
        {
            return Leitor.Ler(arquivo);
        }
        catch (Exception)
        {
            // A mensagem do erro pode trazer um pedaço do documento, então não é mostrada.
            return null;
        }
    }

    private static string? Problema(LaudoLido? laudo) => laudo switch
    {
        null => "não consegui abrir (pode ter senha ou estar danificado)",
        { TemTexto: false } => "sem texto: é imagem ou documento escaneado",
        _ => null,
    };

    private static void Motivos(string titulo, IEnumerable<string> motivos, TextWriter saida)
    {
        var grupos = motivos.GroupBy(m => m).OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.Ordinal).ToList();
        if (grupos.Count == 0) return;
        saida.WriteLine($"{titulo}:");
        foreach (var g in grupos) saida.WriteLine($"  {g.Count(),3}  {g.Key}");
    }
}

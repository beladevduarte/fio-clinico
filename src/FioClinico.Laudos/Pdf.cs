using System.Globalization;
using System.Text;

namespace FioClinico.Laudos;

public enum Fonte { Normal, Negrito, Monoespacada }

public sealed record Cor(decimal R, decimal G, decimal B)
{
    public static readonly Cor Preto = new(0, 0, 0);
    public static readonly Cor Cinza = new(0.4m, 0.4m, 0.4m);
    public static readonly Cor Branco = new(1m, 1m, 1m);
}

/// <summary>Retângulo em pontos, com origem no canto inferior esquerdo da página, como no próprio PDF.</summary>
public sealed record Caixa(decimal X, decimal Y, decimal Largura, decimal Altura);

public sealed record TextoDesenhado(string Texto, Caixa Caixa);

/// <summary>
/// Escritor de PDF pequeno e determinístico: sem data de criação, sem identificador aleatório e sem
/// compressão. A mesma entrada gera os mesmos bytes.
/// </summary>
public sealed class DocumentoPdf(string titulo)
{
    private readonly List<PaginaPdf> _paginas = [];

    public IReadOnlyList<PaginaPdf> Paginas => _paginas;

    public PaginaPdf NovaPagina()
    {
        var pagina = new PaginaPdf(_paginas.Count + 1);
        _paginas.Add(pagina);
        return pagina;
    }

    public byte[] Salvar()
    {
        // 1 catálogo, 2 páginas, 3 informações, 4 a 6 fontes; depois um par (página, conteúdo) por folha.
        const int primeiraPagina = 7;
        var filhos = string.Join(' ', _paginas.Select((_, i) => $"{primeiraPagina + i * 2} 0 R"));
        var objetos = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R /Lang (pt-BR) >>",
            $"<< /Type /Pages /Count {_paginas.Count} /Kids [{filhos}] >>",
            $"<< /Title ({PaginaPdf.Escapar(titulo)}) /Subject (Documento fictício para teste de software) /Producer (Fio Clínico) >>",
            ObjetoFonte("Helvetica"),
            ObjetoFonte("Helvetica-Bold"),
            ObjetoFonte("Courier"),
        };

        for (var i = 0; i < _paginas.Count; i++)
        {
            var conteudo = _paginas[i].Conteudo;
            objetos.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PaginaPdf.LarguraA4} {PaginaPdf.AlturaA4}] " +
                        $"/Resources << /Font << /F1 4 0 R /F2 5 0 R /F3 6 0 R >> >> /Contents {primeiraPagina + i * 2 + 1} 0 R >>");
            objetos.Add($"<< /Length {conteudo.Length} >>\nstream\n{conteudo}endstream");
        }

        // Em Latin-1 cada caractere é um byte, então a posição no texto é a posição no arquivo.
        // O comentário com bytes altos avisa programas antigos de que o arquivo é binário.
        var pdf = new StringBuilder("%PDF-1.4\n%âãÏÓ\n");
        var posicoes = new List<int>();
        for (var i = 0; i < objetos.Count; i++)
        {
            posicoes.Add(pdf.Length);
            pdf.Append($"{i + 1} 0 obj\n{objetos[i]}\nendobj\n");
        }

        var inicioDaTabela = pdf.Length;
        pdf.Append($"xref\n0 {objetos.Count + 1}\n0000000000 65535 f \n");
        foreach (var posicao in posicoes) pdf.Append($"{posicao:D10} 00000 n \n");
        pdf.Append($"trailer\n<< /Size {objetos.Count + 1} /Root 1 0 R /Info 3 0 R >>\nstartxref\n{inicioDaTabela}\n%%EOF\n");
        return Encoding.Latin1.GetBytes(pdf.ToString());
    }

    private static string ObjetoFonte(string nome) =>
        $"<< /Type /Font /Subtype /Type1 /BaseFont /{nome} /Encoding /WinAnsiEncoding >>";
}

public sealed class PaginaPdf(int numero)
{
    public const int LarguraA4 = 595;
    public const int AlturaA4 = 842;

    private readonly StringBuilder _conteudo = new();
    private readonly List<TextoDesenhado> _textos = [];

    public int Numero => numero;

    public string Conteudo => _conteudo.ToString();

    public IReadOnlyList<TextoDesenhado> Textos => _textos;

    /// <summary>Escreve uma linha de texto. Com <paramref name="aDireita"/>, x é a borda direita.</summary>
    public Caixa Texto(decimal x, decimal y, string texto, Fonte fonte = Fonte.Normal, decimal tamanho = 9m, Cor? cor = null, bool aDireita = false)
    {
        var largura = Metricas.Largura(texto, fonte, tamanho);
        if (aDireita) x -= largura;
        var (r, g, b) = cor ?? Cor.Preto;
        _conteudo.Append($"{N(r)} {N(g)} {N(b)} rg\nBT /F{(int)fonte + 1} {N(tamanho)} Tf {N(x)} {N(y)} Td ({Escapar(texto)}) Tj ET\n");

        // A linha de base fica um pouco acima do fundo da caixa, por causa das letras que descem.
        var caixa = new Caixa(Math.Round(x, 2), Math.Round(y - tamanho * 0.22m, 2), Math.Round(largura, 2), tamanho);
        _textos.Add(new(texto, caixa));
        return caixa;
    }

    public void Linha(decimal x1, decimal y, decimal x2, Cor? cor = null, decimal espessura = 0.6m)
    {
        var (r, g, b) = cor ?? Cor.Cinza;
        _conteudo.Append($"{N(r)} {N(g)} {N(b)} RG {N(espessura)} w {N(x1)} {N(y)} m {N(x2)} {N(y)} l S\n");
    }

    public void Retangulo(decimal x, decimal y, decimal largura, decimal altura, Cor cor) =>
        _conteudo.Append($"{N(cor.R)} {N(cor.G)} {N(cor.B)} rg {N(x)} {N(y)} {N(largura)} {N(altura)} re f\n");

    internal static string Escapar(string texto)
    {
        foreach (var c in texto)
        {
            if (c is < ' ' or > '\u00ff' or (> '~' and < '\u00a0'))
                throw new ArgumentException($"Caractere fora da fonte do PDF: U+{(int)c:X4} em \"{texto}\"", nameof(texto));
        }

        return texto.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }

    private static string N(decimal valor) => valor.ToString("0.##", CultureInfo.InvariantCulture);
}

/// <summary>Larguras das fontes padrão do PDF, em milésimos do tamanho da letra.</summary>
public static class Metricas
{
    private static readonly int[] Normal =
    [
        278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
        1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778,
        667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
        333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556,
        556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584,
    ];

    private static readonly int[] Negrito =
    [
        278, 333, 474, 556, 556, 889, 722, 238, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 333, 333, 584, 584, 584, 611,
        975, 722, 722, 722, 722, 667, 611, 778, 722, 278, 556, 722, 611, 833, 722, 778,
        667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 333, 278, 333, 584, 556,
        333, 556, 611, 556, 611, 556, 333, 611, 611, 278, 278, 556, 278, 889, 611, 611,
        611, 611, 389, 556, 333, 611, 556, 778, 556, 556, 500, 389, 280, 389, 584,
    ];

    private const string ComAcento = "áàâãäéèêëíìîïóòôõöúùûüçñÁÀÂÃÄÉÈÊËÍÌÎÏÓÒÔÕÖÚÙÛÜÇÑ";
    private const string SemAcento = "aaaaaeeeeiiiiooooouuuucnAAAAAEEEEIIIIOOOOOUUUUCN";

    public static decimal Largura(string texto, Fonte fonte, decimal tamanho) =>
        texto.Sum(c => LarguraDe(c, fonte)) * tamanho / 1000m;

    private static int LarguraDe(char c, Fonte fonte)
    {
        if (fonte == Fonte.Monoespacada) return 600;
        var negrito = fonte == Fonte.Negrito;
        if (c is '²' or '³') return 333;
        if (c == 'µ') return negrito ? 611 : 556;
        // O "i" com acento é mais largo que o "i" comum na fonte normal.
        if (!negrito && "íìîï".Contains(c)) return 278;

        var acento = ComAcento.IndexOf(c);
        var letra = acento >= 0 ? SemAcento[acento] : c;
        if (letra is < ' ' or > '~') throw new ArgumentException($"Largura desconhecida para U+{(int)c:X4}", nameof(c));
        return (negrito ? Negrito : Normal)[letra - ' '];
    }
}

using System.Text;
using UglyToad.PdfPig.Content;

namespace FioClinico.Leitura;

/// <summary>
/// Pedaço de texto em que cada caractere sabe de que letra da página veio. <see cref="Normal"/> tem o
/// mesmo tamanho de <see cref="Original"/>, então uma posição encontrada num vale no outro.
/// </summary>
internal sealed class Trecho
{
    private readonly StringBuilder _original = new();
    private readonly List<Letter?> _letras = [];
    private string? _normal;

    public string Original => _original.ToString();

    public string Normal => _normal ??= Normalizacao.Normalizar(Original);

    public int Tamanho => _letras.Count;

    public Letter? LetraEm(int indice) => _letras[indice];

    public void Acrescentar(string texto, Letter? letra)
    {
        _normal = null;
        _original.Append(texto);
        for (var i = 0; i < texto.Length; i++) _letras.Add(letra);
    }

    public Trecho APartirDe(int inicio)
    {
        var resto = new Trecho();
        for (var i = inicio; i < Tamanho; i++) resto.Acrescentar(_original[i].ToString(), _letras[i]);
        return resto;
    }

    public Posicao PosicaoDe(int inicio, int tamanho)
    {
        var letras = _letras.Skip(inicio).Take(tamanho).OfType<Letter>().ToList();
        var x = letras.Min(l => l.StartBaseLine.X);
        var altura = letras.Max(l => l.PointSize);
        return new(Math.Round(x, 2), Math.Round(letras[0].StartBaseLine.Y - altura * 0.22, 2),
            Math.Round(letras.Max(l => l.EndBaseLine.X) - x, 2), Math.Round(altura, 2));
    }
}

/// <summary>Uma linha da página. Espaço largo entre letras vira tabulação e indica outra coluna.</summary>
internal sealed class Linha
{
    private const double VaoDeEspaco = 0.15;
    private const double VaoDeColuna = 1.5;

    private readonly List<Letter> _letras;

    private Linha(List<Letter> letras)
    {
        _letras = [.. letras.OrderBy(l => l.StartBaseLine.X)];
        Trecho = Montar(_letras);
    }

    public Trecho Trecho { get; }

    public double Base => _letras[0].StartBaseLine.Y;

    public double Altura => _letras.Max(l => l.PointSize);

    /// <summary>A parte da linha entre duas posições horizontais, para laudos com exames lado a lado.</summary>
    public Trecho Entre(double esquerda, double direita) =>
        Montar([.. _letras.Where(l => l.StartBaseLine.X >= esquerda && l.StartBaseLine.X < direita)]);

    public static List<Linha> De(Page pagina)
    {
        var linhas = new List<Linha>();
        var atual = new List<Letter>();
        foreach (var letra in pagina.Letters.Where(l => !string.IsNullOrWhiteSpace(l.Value)).OrderByDescending(l => l.StartBaseLine.Y))
        {
            if (atual.Count > 0 && atual[0].StartBaseLine.Y - letra.StartBaseLine.Y > letra.PointSize * 0.3)
            {
                linhas.Add(new(atual));
                atual = [];
            }

            atual.Add(letra);
        }

        if (atual.Count > 0) linhas.Add(new(atual));
        return linhas;
    }

    private static Trecho Montar(List<Letter> letras)
    {
        var trecho = new Trecho();
        for (var i = 0; i < letras.Count; i++)
        {
            if (i > 0)
            {
                var vao = (letras[i].StartBaseLine.X - letras[i - 1].EndBaseLine.X) / letras[i].PointSize;
                if (vao > VaoDeColuna) trecho.Acrescentar("\t", null);
                else if (vao > VaoDeEspaco) trecho.Acrescentar(" ", null);
            }

            trecho.Acrescentar(letras[i].Value, letras[i]);
        }

        return trecho;
    }
}

internal static class Normalizacao
{
    private const string De = "áàâãäéèêëíìîïóòôõöúùûüçñ\u00b5\u03bc–—";
    private const string Para = "aaaaaeeeeiiiiooooouuuucnuu--";

    /// <summary>Minúsculas e sem acento, um caractere para cada caractere.</summary>
    public static string Normalizar(string texto) => string.Create(texto.Length, texto, static (saida, entrada) =>
    {
        for (var i = 0; i < entrada.Length; i++)
        {
            var c = char.ToLowerInvariant(entrada[i]);
            var posicao = De.IndexOf(c);
            saida[i] = posicao >= 0 ? Para[posicao] : c;
        }
    });
}

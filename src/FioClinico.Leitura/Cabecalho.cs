using System.Text.RegularExpressions;

namespace FioClinico.Leitura;

internal enum TipoDeColuna { Outra, Atual, Anterior, Referencia, Minimo, Maximo }

/// <summary>
/// Linha de títulos de uma tabela. Serve para saber a que coluna um número pertence, principalmente
/// quando o laudo mostra o resultado atual ao lado dos anteriores.
/// </summary>
internal sealed class Cabecalho
{
    private static readonly Regex Titulo = new(
        @"(?<anterior>(?:resultados? )?anterior(?:es)?)|(?<data>\d{1,2}/\d{1,2}/(?:\d{4}|\d{2}))|(?<atual>resultado(?: atual)?|atual|valor encontrado)" +
        @"|(?<referencia>(?:(?:valor(?:es)?|intervalo|faixa) de )?referencia|vr)|(?<minimo>min(?:imo|\.|(?![a-z])))|(?<maximo>max(?:imo|\.|(?![a-z])))|(?<outra>exames?|analitos?|testes?|unidades?|metodo|material)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly List<(TipoDeColuna Tipo, Posicao Posicao)> _colunas;

    private Cabecalho(List<(TipoDeColuna, Posicao)> colunas) => _colunas = colunas;

    /// <summary>Devolve nulo quando a linha não é um cabeçalho. A data igual à da coleta marca a coluna atual.</summary>
    public static Cabecalho? De(Trecho linha, DateOnly? coleta)
    {
        var titulos = Titulo.Matches(linha.Normal).ToList();
        if (titulos.Count < 2) return null;

        // Fora os títulos, só pode sobrar o nome da seção na primeira coluna. Número solto indica resultado.
        var sobra = Titulo.Replace(linha.Normal, "");
        var colunas = sobra.Split('\t');
        if (sobra.Any(char.IsDigit) || colunas.Skip(1).Any(c => c.Any(char.IsLetter))) return null;
        if (colunas[0].Any(char.IsLetter) && titulos.Any(t => t.Groups["data"].Success && !linha.Normal[..t.Index].Contains('\t'))) return null;

        var datas = titulos.Where(t => t.Groups["data"].Success).Select(t => Padroes.LerData(t.Value)).OfType<DateOnly>().ToList();
        DateOnly? atual = datas.Count == 0 ? null : coleta is { } c && datas.Contains(c) ? c : datas.Max();
        return new([.. titulos.Select(t => (TipoDe(t, atual), linha.PosicaoDe(t.Index, t.Length)))]);
    }

    public bool SeparaLimites => _colunas.Any(c => c.Tipo == TipoDeColuna.Minimo) && _colunas.Any(c => c.Tipo == TipoDeColuna.Maximo);

    public TipoDeColuna ColunaDe(Posicao numero) => _colunas.MinBy(c => Distancia(c.Posicao, numero)).Tipo;

    private static TipoDeColuna TipoDe(Match titulo, DateOnly? atual)
    {
        if (titulo.Groups["data"].Success) return Padroes.LerData(titulo.Value) == atual ? TipoDeColuna.Atual : TipoDeColuna.Anterior;
        if (titulo.Groups["anterior"].Success) return TipoDeColuna.Anterior;
        if (titulo.Groups["atual"].Success) return TipoDeColuna.Atual;
        if (titulo.Groups["minimo"].Success) return TipoDeColuna.Minimo;
        if (titulo.Groups["maximo"].Success) return TipoDeColuna.Maximo;
        return titulo.Groups["referencia"].Success ? TipoDeColuna.Referencia : TipoDeColuna.Outra;
    }

    // A coluna pode estar alinhada à esquerda, à direita ou ao centro: vale o alinhamento que mais se aproxima.
    private static double Distancia(Posicao a, Posicao b) => Math.Min(
        Math.Abs(a.X - b.X),
        Math.Min(Math.Abs(a.X + a.Largura - b.X - b.Largura), Math.Abs(a.X + a.Largura / 2 - b.X - b.Largura / 2)));
}

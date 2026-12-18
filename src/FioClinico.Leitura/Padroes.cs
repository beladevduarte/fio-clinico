using System.Globalization;
using System.Text.RegularExpressions;

namespace FioClinico.Leitura;

/// <summary>Números, limites e datas no texto já normalizado.</summary>
internal static class Padroes
{
    private const RegexOptions Opcoes = RegexOptions.Compiled | RegexOptions.CultureInvariant;

    // Não aceita pedaço de data nem de número maior.
    private const string Numero = @"(?<![\d/]|\d[.,])(?:\d{1,3}(?:\.\d{3})+(?:,\d+)?|\d+(?:,\d+)?|\d+\.\d+)(?!\d|/\d|[.,]\d)";
    private const string MenorQue = @"<=?|inferior a|menor que|abaixo de|ate";
    private const string MaiorQue = @">=?|superior a|maior que|acima de";

    public static readonly Regex Valor = new($@"(?:(?<menor>{MenorQue})\s*|(?<maior>{MaiorQue})\s*)?(?<numero>{Numero})", Opcoes);

    public static readonly Regex UnidadeLogoDepois = new($@"\G\s?{Vocabulario.Unidade}", Opcoes);

    public static readonly Regex DataEntreParenteses = new(@"\G\s*\(\s*\d{1,2}/\d{1,2}/\d{2,4}", Opcoes);

    /// <summary>"4,00 a 11,00", "de 4,00 até 11,00", "4,00 - 11,00" ou um limite só.</summary>
    public static readonly Regex Intervalo = new($@"(?:de )?(?<min>{Numero})\s*(?:a|ate|-)\s*(?<max>{Numero})", Opcoes);

    public static readonly Regex Limite = new(
        $@"(?:{MenorQue})\s*(?<max>{Numero})|(?:{MaiorQue})\s*(?<min>{Numero})", Opcoes);

    public static readonly Regex RotuloDeReferencia = new(@"(?:valor(?:es)? de )?(?:referencia|ref\.)\s*:?\s*", Opcoes);

    public static readonly Regex Mulheres = new(@"\b(?:mulher(?:es)?|feminino)\b", Opcoes);
    public static readonly Regex Homens = new(@"\b(?:homem|homens|masculino)\b", Opcoes);

    private static readonly string[] Meses =
    [
        "janeiro", "fevereiro", "marco", "abril", "maio", "junho",
        "julho", "agosto", "setembro", "outubro", "novembro", "dezembro",
    ];

    private static readonly string Data =
        $@"(?:(?<dia>\d{{1,2}})/(?<mes>\d{{1,2}})/(?<ano>\d{{4}}|\d{{2}})(?!\d)|(?<dia>\d{{1,2}})º? de (?<nomeDoMes>{string.Join('|', Meses)}) de (?<ano>\d{{4}}))";

    private static readonly Regex Coleta = Rotulada("colet|colhid");
    private static readonly Regex Emissao = Rotulada("emiss|emitid|liberad");
    private static readonly Regex Nascimento = Rotulada("nasc");
    private static readonly Regex SexoEscrito = new(@"\b(?<sexo>feminino|masculino)\b|\bsexo\s*:?\s*(?<sexo>[fm])\b", Opcoes);

    public static DateOnly? DataDeColeta(string texto) => DataEm(Coleta, texto);

    public static DateOnly? DataDeEmissao(string texto) => DataEm(Emissao, texto);

    public static DateOnly? DataDeNascimento(string texto) => DataEm(Nascimento, texto);

    public static string? Sexo(string texto) => SexoEscrito.Match(texto) is { Success: true } m
        ? m.Groups["sexo"].Value[0] == 'f' ? "feminino" : "masculino"
        : null;

    public static decimal Converter(string numero)
    {
        // Ponto seguido de três dígitos é milhar. Um ponto só, com outra quantidade, é decimal.
        var milhar = numero.Contains(',') || Regex.IsMatch(numero, @"^\d{1,3}(\.\d{3})+$");
        var texto = milhar ? numero.Replace(".", "").Replace(',', '.') : numero;
        return decimal.Parse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }

    private static Regex Rotulada(string rotulo) => new($@"(?:{rotulo})[^\d]{{0,30}}{Data}", Opcoes);

    private static DateOnly? DataEm(Regex regex, string texto)
    {
        foreach (Match m in regex.Matches(texto))
        {
            var ano = int.Parse(m.Groups["ano"].Value, CultureInfo.InvariantCulture);
            if (ano < 100) ano += 2000;
            var mes = m.Groups["nomeDoMes"].Success
                ? Array.IndexOf(Meses, m.Groups["nomeDoMes"].Value) + 1
                : int.Parse(m.Groups["mes"].Value, CultureInfo.InvariantCulture);
            var dia = int.Parse(m.Groups["dia"].Value, CultureInfo.InvariantCulture);
            if (ano >= 1900 && mes is >= 1 and <= 12 && dia >= 1 && dia <= DateTime.DaysInMonth(ano, mes)) return new(ano, mes, dia);
        }

        return null;
    }
}

using System.Globalization;
using System.Text.RegularExpressions;

namespace FioClinico.Leitura;

/// <summary>Números, limites e datas no texto já normalizado.</summary>
internal static class Padroes
{
    private const RegexOptions Opcoes = RegexOptions.Compiled | RegexOptions.CultureInvariant;

    // Não aceita pedaço de data, de número maior nem de unidade, como o 10 de "10³". Número comprido demais é código de barras.
    private const string Numero = @"(?<![\w/]|\d[.,])(?:\d{1,3}(?:\.\d{3}){1,3}(?:,\d+)?|\d{1,12}(?:,\d{1,6})?|\d{1,12}\.\d{1,6})(?!\d|/\d|[.,]\d|[³⁶^])";
    private const string MenorQue = @"<=?|≤|(?:inferior|menor) ou igual a|inferior a|menor que|abaixo de|ate";
    private const string MaiorQue = @">=?|≥|(?:superior|maior) ou igual a|superior a|maior que|acima de";

    public static readonly Regex Valor = new($@"(?:(?<menor>{MenorQue}) *|(?<maior>{MaiorQue}) *)?(?<numero>{Numero})", Opcoes);

    public static readonly Regex UnidadeLogoDepois = new($@"\G\s?{Vocabulario.Unidade}", Opcoes);

    public static readonly Regex UnidadeSolta = new($@"(?<![\w/³]){Vocabulario.Unidade}", Opcoes);

    public static readonly Regex RotuloDeResultado = new(@"\bresultado\b(?! anterior)", Opcoes);

    /// <summary>O que pode vir antes do resultado quando ele não está na linha do nome.</summary>
    public static readonly Regex AntesDeResultado = new(@"(?:^|\b(?:resultado|valor|atual|obtido|encontrado))[\s:.]*$", Opcoes);

    public static readonly Regex AntesDeFaixa = new(@"^[\s(\[]*(?:[a-z ]+:?)?\s*$", Opcoes);

    /// <summary>Observação, método e histórico trazem números que não são resultado.</summary>
    public static readonly Regex LinhaDeApoio = new(@"^\s*(?:nota|obs|observac|metodo|material|valor(?:es)? |referencia|desejavel|fonte)|\banterior(?:es)?\b", Opcoes);

    public static readonly Regex SemResultado = new(@"\bnao (?:realizad|colhid|analisad)|\bcancelad|\bpendente\b|\bmaterial insuficiente\b", Opcoes);

    public static readonly Regex MaterialUrina = new(@"\bmaterial\b[^\n]*\burina\b", Opcoes);

    public static readonly Regex DataEntreParenteses = new(@"\G\s*\(\s*\d{1,2}/\d{1,2}/\d{2,4}", Opcoes);

    public static readonly Regex ResultadoComData = new(@"[^\t\n]*\(\s*\d{1,2}/\d{1,2}/\d{2,4}\s*\)", Opcoes);

    /// <summary>"4,00 a 11,00", "de 4,00 até 11,00", "4,00 - 11,00" ou um limite só.</summary>
    public static readonly Regex Intervalo = new($@"(?:de )?(?<min>{Numero}) *(?:a|ate|-) *(?<max>{Numero})", Opcoes);

    public static readonly Regex Limite = new(
        $@"(?:{MenorQue}) *(?<max>{Numero})|(?:{MaiorQue}) *(?<min>{Numero})", Opcoes);

    public static readonly Regex RotuloDeReferencia = new(@"(?:valor(?:es)? de )?(?:referencia|ref\.)\s*:?\s*", Opcoes);

    public static readonly Regex Mulheres = new(@"\b(?:mulher(?:es)?|feminino)\b", Opcoes);
    public static readonly Regex Homens = new(@"\b(?:homem|homens|masculino)\b", Opcoes);

    /// <summary>"H:", "M:" ou "F:" no lugar da palavra. O M é de mulher ao lado de H e de masculino ao lado de F.</summary>
    public static readonly Regex LetraDeSexo = new(@"(?<![a-z])(?<letra>[hmf]) *:", Opcoes);

    /// <summary>"Acima de 18 anos" e "de 18 a 60 anos" dizem de quem é a faixa, não são a faixa.</summary>
    public static readonly Regex Idade = new(
        $@"(?:(?:{MenorQue}|{MaiorQue}|a partir de|de) *)?\d{{1,3}}(?: *(?:a|ate|-|e) *\d{{1,3}})? *(?:anos?|meses|mes)\b", Opcoes);

    private static readonly string[] Meses =
    [
        "janeiro", "fevereiro", "marco", "abril", "maio", "junho",
        "julho", "agosto", "setembro", "outubro", "novembro", "dezembro",
    ];

    private static readonly string Data =
        $@"(?:(?<dia>\d{{1,2}})(?<sep>[/.-])(?<mes>\d{{1,2}})\k<sep>(?<ano>\d{{4}}|\d{{2}})(?!\d)|(?<dia>\d{{1,2}})º? de (?<nomeDoMes>{string.Join('|', Meses)}) de (?<ano>\d{{4}}))";

    private static readonly Regex SoData = new(Data, Opcoes);
    // Campo de coleta vazio não pode pegar a data de nascimento que vem logo depois.
    private static readonly Regex Coleta = Rotulada("colet|colhid", "nasc");
    private static readonly Regex Emissao = Rotulada("emiss|emitid|libera|data do laudo", "nasc");
    private static readonly Regex Nascimento = Rotulada("nasc");
    private static readonly Regex SexoRotulado = new(@"\bsexo\s*:?\s*(?<sexo>feminino|masculino|[fm])\b(?!\s*:)", Opcoes);
    private static readonly Regex SexoSolto = new(@"\b(?<sexo>feminino|masculino)\b(?!\s*:)", Opcoes);

    public static DateOnly? DataDeColeta(string texto) => DataEm(Coleta, texto);

    public static DateOnly? DataDeEmissao(string texto) => DataEm(Emissao, texto);

    /// <param name="limite">Ninguém nasce depois da coleta: "15/01/50" num laudo de 2025 é 1950.</param>
    public static DateOnly? DataDeNascimento(string texto, DateOnly limite) => DataEm(Nascimento, texto, limite);

    /// <summary>
    /// O sexo do paciente, e não o da tabela de referência: "Masculino: 13,5 a 17,5" não diz quem fez o exame.
    /// Nulo quando o laudo não diz ou diz os dois.
    /// </summary>
    public static string? Sexo(string texto)
    {
        var semFaixas = string.Join('\n', texto.Split('\n').Where(l => Referencia.PrimeiraFaixa(Idade.Replace(l, " ")) is null));
        return Unico(SexoRotulado) ?? Unico(SexoSolto);

        string? Unico(Regex regex)
        {
            var letras = regex.Matches(semFaixas).Select(m => m.Groups["sexo"].Value[0]).Distinct().ToList();
            return letras.Count != 1 ? null : letras[0] == 'f' ? "feminino" : "masculino";
        }
    }

    /// <param name="pontoDecimal">Se "2.345" é 2,345 neste exame, e não dois mil. "0.012" nunca é milhar.</param>
    public static decimal Converter(string numero, bool pontoDecimal)
    {
        var umPontoSo = numero.Count(c => c == '.') == 1;
        var milhar = numero.Contains(',')
            || (Regex.IsMatch(numero, @"^\d{1,3}(\.\d{3})+$") && !(umPontoSo && (pontoDecimal || numero.StartsWith("0.", StringComparison.Ordinal))));
        var texto = milhar ? numero.Replace(".", "").Replace(',', '.') : numero;
        return decimal.Parse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }

    private static Regex Rotulada(string rotulo, string outro = "(?!)") => new($@"(?:{rotulo})(?:(?!{outro})[^\d]){{0,30}}{Data}", Opcoes);

    public static DateOnly? LerData(string texto) => DataEm(SoData, texto);

    private static DateOnly? DataEm(Regex regex, string texto, DateOnly? limite = null)
    {
        foreach (Match m in regex.Matches(texto))
        {
            var ano = int.Parse(m.Groups["ano"].Value, CultureInfo.InvariantCulture);
            var anoCurto = ano < 100;
            if (anoCurto) ano += 2000;
            var mes = m.Groups["nomeDoMes"].Success
                ? Array.IndexOf(Meses, m.Groups["nomeDoMes"].Value) + 1
                : int.Parse(m.Groups["mes"].Value, CultureInfo.InvariantCulture);
            var dia = int.Parse(m.Groups["dia"].Value, CultureInfo.InvariantCulture);
            if (ano >= 1900 && mes is >= 1 and <= 12 && dia >= 1 && dia <= DateTime.DaysInMonth(ano, mes))
            {
                var data = new DateOnly(ano, mes, dia);
                return anoCurto && data > limite ? data.AddYears(-100) : data;
            }
        }

        return null;
    }
}

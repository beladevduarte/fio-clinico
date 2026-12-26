using System.Text.RegularExpressions;

namespace FioClinico.Leitura;

/// <summary>
/// Nomes e unidades usados no Brasil para os exames que a leitura reconhece, já normalizados.
/// Acrescentar um exame é acrescentar uma linha aqui.
/// </summary>
internal static class Vocabulario
{
    private sealed record Exame(string Codigo, string[] Nomes, string[] Unidades);

    private static readonly string[] Contagem = ["/mm³", "/ul", "/mcl", "mil/mm³", "mil/ul", "mil/mcl", "10³/mm³", "10³/ul", "10³/mcl"];

    private static readonly Exame[] Exames =
    [
        new("HEMACIAS", ["hemacias", "eritrocitos", "globulos vermelhos"], ["milhoes/mm³", "milhoes/ul", "milhoes/mcl", "10⁶/mm³", "10⁶/ul", "10⁶/mcl"]),
        new("HEMOGLOBINA", ["hemoglobina", "hb"], ["g/dl", "g%"]),
        new("HEMATOCRITO", ["hematocrito", "ht"], ["%"]),
        new("VCM", ["vcm", "v.c.m.", "v.c.m", "vgm", "v.g.m.", "volume corpuscular medio", "volume globular medio"], ["fl", "u³"]),
        new("LEUCOCITOS", ["leucocitos", "leucocitos totais", "globulos brancos", "contagem de leucocitos", "leucometria", "leucometria global"], Contagem),
        new("PLAQUETAS", ["plaquetas", "contagem de plaquetas", "plaquetometria"], Contagem),
        new("GLICOSE", ["glicose", "glicose em jejum", "glicose de jejum", "glicose serica", "glicose plasmatica", "glicemia", "glicemia em jejum", "glicemia de jejum"], ["mg/dl", "mmol/l"]),
        new("COLESTEROL_TOTAL", ["colesterol total"], ["mg/dl", "mmol/l"]),
        new("COLESTEROL_HDL", ["colesterol hdl", "hdl colesterol", "hdl-colesterol", "colesterol-hdl", "colesterol - hdl", "hdl-c", "hdl"], ["mg/dl", "mmol/l"]),
        new("COLESTEROL_LDL", ["colesterol ldl", "ldl colesterol", "ldl-colesterol", "colesterol-ldl", "colesterol - ldl", "ldl-c", "ldl"], ["mg/dl", "mmol/l"]),
        new("TRIGLICERIDES", ["triglicerides", "triglicerideos"], ["mg/dl", "mmol/l"]),
        new("TSH", ["tsh", "tsh ultrassensivel", "hormonio tireoestimulante", "hormonio tireoestimulante (tsh)", "tsh - hormonio tireoestimulante", "hormonio tireoestimulante - tsh", "tireotrofina"], ["uui/ml", "mcui/ml", "mui/l", "mui/ml"]),
        new("CREATININA", ["creatinina", "creatinina serica"], ["mg/dl", "umol/l"]),
    ];

    private static readonly Dictionary<string, string> CodigoPorNome =
        Exames.SelectMany(e => e.Nomes.Select(nome => (nome, e.Codigo))).ToDictionary(p => p.nome, p => p.Codigo);

    private static readonly Dictionary<string, HashSet<string>> UnidadesPorCodigo =
        Exames.ToDictionary(e => e.Codigo, e => e.Unidades.ToHashSet());

    /// <summary>
    /// Nome de exame no começo da linha ou de uma coluna, ou depois de "Dosagem de". Se outra palavra vem logo em seguida, é outro
    /// exame: "Hemoglobina glicada" não é hemoglobina, e "Colesterol HDL/LDL" é uma razão.
    /// </summary>
    public static readonly Regex Nome = new(
        $@"(?:^|\t) ?(?:(?:dosagem|determinacao) d[eao] )?(?<nome>{Alternativas(CodigoPorNome.Keys)})(?![\w]| ?[a-z/])", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>Padrão de unidade, do mais longo para o mais curto. Aceita "mm3" no lugar de "mm³".</summary>
    public static readonly string Unidade =
        $@"(?<unidade>{Alternativas(UnidadesPorCodigo.Values.SelectMany(u => u).Distinct()).Replace("mm³", "mm[³3]").Replace("10³", "(?:x ?)?10(?:³|\\^3)")})(?![\w/])";

    public static string CodigoDe(string nome) => CodigoPorNome[nome];

    public static bool UnidadeCombina(string codigo, string unidadeNormal) =>
        UnidadesPorCodigo[codigo].Contains(unidadeNormal.Replace("mm3", "mm³").Replace("10^3", "10³").Replace("x ", "").Replace("x", ""));

    private static string Alternativas(IEnumerable<string> textos) =>
        string.Join('|', textos.OrderByDescending(t => t.Length).ThenBy(t => t, StringComparer.Ordinal).Select(Regex.Escape));
}

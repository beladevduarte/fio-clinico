namespace FioClinico.Demonstracao;

/// <summary>
/// Põe na mesma escala o exame que cada laboratório escreve de um jeito. Sem isso, plaquetas de
/// 245.000 /mm³ e de 245 mil/mm³ pareceriam uma queda de mil vezes no gráfico.
/// </summary>
public static class Unidades
{
    private static readonly Dictionary<string, (string Padrao, Dictionary<string, decimal> Fatores)> Tabela = new()
    {
        ["HEMACIAS"] = ("milhões/mm³", Iguais("milhões/mm³", "milhões/µL")),
        ["HEMOGLOBINA"] = ("g/dL", Iguais("g/dL")),
        ["HEMATOCRITO"] = ("%", Iguais("%")),
        ["VCM"] = ("fL", Iguais("fL")),
        ["LEUCOCITOS"] = ("/mm³", Contagem()),
        ["PLAQUETAS"] = ("/mm³", Contagem()),
        ["GLICOSE"] = ("mg/dL", Iguais("mg/dL")),
        ["COLESTEROL_TOTAL"] = ("mg/dL", Iguais("mg/dL")),
        ["COLESTEROL_HDL"] = ("mg/dL", Iguais("mg/dL")),
        ["COLESTEROL_LDL"] = ("mg/dL", Iguais("mg/dL")),
        ["TRIGLICERIDES"] = ("mg/dL", Iguais("mg/dL")),
        ["TSH"] = ("µUI/mL", Iguais("µUI/mL", "mUI/L")),
        ["CREATININA"] = ("mg/dL", Iguais("mg/dL")),
    };

    public static string Padrao(string codigo) => Tabela[codigo].Padrao;

    /// <summary>Nulo quando não há conversão conhecida: o valor aparece no laudo, mas fica fora do gráfico.</summary>
    public static decimal? Fator(string codigo, string? unidade) =>
        unidade is not null && Tabela[codigo].Fatores.TryGetValue(unidade, out var fator) ? fator : null;

    private static Dictionary<string, decimal> Iguais(params string[] unidades) => unidades.ToDictionary(u => u, _ => 1m);

    private static Dictionary<string, decimal> Contagem() => new()
    {
        ["/mm³"] = 1, ["/µL"] = 1, ["mil/mm³"] = 1000, ["mil/µL"] = 1000, ["10³/mm³"] = 1000, ["10³/µL"] = 1000,
    };
}

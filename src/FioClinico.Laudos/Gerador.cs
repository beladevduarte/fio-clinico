using FioClinico.Laudos.Modelos;

namespace FioClinico.Laudos;

public sealed record Arquivo(string Nome, byte[] Conteudo);

/// <summary>
/// Gera o conjunto de teste: 10 pessoas inventadas, com um laudo em cada laboratório ao longo do tempo.
/// Cada pessoa tem, portanto, um histórico espalhado por cinco formatos diferentes.
/// À parte, há formatos inéditos, criados depois do leitor, para medir o que acontece com um laudo
/// que ninguém previu.
/// </summary>
public static class Gerador
{
    public const string PastaDosIneditos = "ineditos";

    private const ulong Semente = 20261218;
    private const ulong SementeDosIneditos = 77003141;

    public static readonly IReadOnlyList<Modelo> Modelos = [new Aurora(), new Baoba(), new Cais(), new Duna(), new Estuario()];

    public static readonly IReadOnlyList<Modelo> ModelosIneditos = [new Foz(), new Garoa(), new Mangue()];

    private static readonly (string Nome, Sexo Sexo)[] Pessoas =
    [
        ("Marina", Sexo.Feminino), ("Otávio", Sexo.Masculino), ("Conceição", Sexo.Feminino), ("João", Sexo.Masculino),
        ("Lívia", Sexo.Feminino), ("Estêvão", Sexo.Masculino), ("Antônia", Sexo.Feminino), ("Caetano", Sexo.Masculino),
        ("Inês", Sexo.Feminino), ("Raimundo", Sexo.Masculino),
    ];

    public static IReadOnlyList<Laudo> Laudos() =>
        Enumerable.Range(1, Pessoas.Length).SelectMany(n => HistoricoDe(n, "p", Semente, Modelos)).ToList();

    public static IReadOnlyList<Laudo> Ineditos() =>
        Enumerable.Range(1, Pessoas.Length).SelectMany(n => HistoricoDe(n, "i", SementeDosIneditos, ModelosIneditos)).ToList();

    public static IEnumerable<Arquivo> Arquivos()
    {
        var conjuntos = Laudos().Select(l => (Pasta: "", Laudo: l)).Concat(Ineditos().Select(l => (Pasta: PastaDosIneditos + "/", Laudo: l)));
        foreach (var (pasta, laudo) in conjuntos)
        {
            var (pdf, gabarito) = laudo.Modelo.Montar(laudo);
            yield return new($"{pasta}{laudo.Id}.pdf", pdf.Salvar());
            yield return new($"{pasta}{laudo.Id}.json", gabarito.ParaJson());
        }
    }

    private static List<Laudo> HistoricoDe(int numero, string prefixo, ulong semente, IReadOnlyList<Modelo> modelos)
    {
        // Uma semente por pessoa: acrescentar alguém no fim da lista não muda os laudos das outras.
        var sorteio = new Sorteio(semente + (ulong)numero * 7919);
        var (nome, sexo) = Pessoas[numero - 1];
        var nascimento = new DateOnly(sorteio.Inteiro(1950, 2000), sorteio.Inteiro(1, 12), sorteio.Inteiro(1, 28));
        var paciente = new Paciente($"{nome} de Exemplo", nascimento, sexo);

        var historico = new List<Laudo>();
        var coleta = new DateOnly(2024, 1, 8).AddDays(sorteio.Inteiro(0, 60));
        for (var i = 0; i < modelos.Count; i++)
        {
            // Cada pessoa começa por um laboratório diferente, para nenhum formato ficar só com laudos antigos.
            var modelo = modelos[(i + numero) % modelos.Count];
            var emissao = coleta.AddDays(sorteio.Inteiro(1, 4));
            var protocolo = sorteio.Inteiro(100000, 999999).ToString();
            historico.Add(new($"{prefixo}{numero:D2}-{i + 1}-{modelo.Id}", paciente, modelo, coleta, emissao, protocolo, Medidas(sorteio, sexo), [.. historico]));
            coleta = coleta.AddDays(sorteio.Inteiro(90, 200));
        }

        return historico;
    }

    private static List<Medida> Medidas(Sorteio sorteio, Sexo sexo)
    {
        var medidas = new List<Medida>();
        medidas.AddRange(Hemograma(sorteio, sexo));
        if (sorteio.Chance(70)) medidas.Add(EmTornoDaFaixa(sorteio, Catalogo.Glicose, sexo));
        if (sorteio.Chance(60)) medidas.AddRange(Lipidograma(sorteio));
        if (sorteio.Chance(60))
        {
            medidas.Add(sorteio.Chance(25)
                ? new(Catalogo.Tsh, 0.01m, AbaixoDoLimite: true)
                : EmTornoDaFaixa(sorteio, Catalogo.Tsh, sexo));
        }

        if (sorteio.Chance(60)) medidas.Add(EmTornoDaFaixa(sorteio, Catalogo.Creatinina, sexo));
        return medidas;
    }

    // Os índices do hemograma dependem uns dos outros. Sortear cada um à parte daria um laudo impossível.
    private static IEnumerable<Medida> Hemograma(Sorteio sorteio, Sexo sexo)
    {
        var hematocrito = EmTornoDaFaixa(sorteio, Catalogo.Hematocrito, sexo).Valor;
        var hemacias = Math.Round(hematocrito * 10m / sorteio.Decimal(78m, 102m, 1), 2);
        yield return new(Catalogo.Hemacias, hemacias);
        yield return new(Catalogo.Hemoglobina, Math.Round(hematocrito / 3m, 1) + sorteio.Decimal(-0.3m, 0.3m, 1));
        yield return new(Catalogo.Hematocrito, hematocrito);
        yield return new(Catalogo.Vcm, Math.Round(hematocrito * 10m / hemacias, 1));
        yield return new(Catalogo.Leucocitos, sorteio.Inteiro(300, 1300) * 10m);
        yield return new(Catalogo.Plaquetas, sorteio.Inteiro(120, 480) * 1000m);
    }

    // Colesterol total = HDL + LDL + triglicérides / 5 (fórmula de Friedewald).
    private static IEnumerable<Medida> Lipidograma(Sorteio sorteio)
    {
        var hdl = sorteio.Inteiro(32, 75);
        var ldl = sorteio.Inteiro(60, 175);
        var triglicerides = sorteio.Inteiro(12, 52) * 5;
        yield return new(Catalogo.ColesterolTotal, hdl + ldl + triglicerides / 5);
        yield return new(Catalogo.Hdl, hdl);
        yield return new(Catalogo.Ldl, ldl);
        yield return new(Catalogo.Triglicerides, triglicerides);
    }

    /// <summary>Passa um pouco da faixa dos dois lados, para haver também valores alterados.</summary>
    private static Medida EmTornoDaFaixa(Sorteio sorteio, Analito analito, Sexo sexo)
    {
        var minimo = analito.FaixaPara(sexo).Minimo!.Value;
        var maximo = analito.FaixaPara(sexo).Maximo!.Value;
        var folga = (maximo - minimo) * 0.2m;
        return new(analito, sorteio.Decimal(Math.Max(minimo - folga, minimo / 2), maximo + folga, analito.Casas));
    }
}

using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace FioClinico.Leitura;

/// <summary>
/// Lê um laudo em PDF com texto, por regras e sem IA. Não sabe de que laboratório o laudo é: procura nomes
/// de exames conhecidos e, perto de cada um, o resultado, a unidade e a referência.
/// </summary>
public static class Leitor
{
    // Até onde abaixo do nome um resultado ou uma referência ainda pertence ao exame, em alturas de letra.
    private const double AlcanceAbaixo = 2.6;

    public static LaudoLido Ler(byte[] pdf)
    {
        List<List<Linha>> paginas;
        try
        {
            using var documento = PdfDocument.Open(pdf);
            paginas = [.. documento.GetPages().Select(Linha.De)];
        }
        catch (Exception erro)
        {
            throw new LaudoIlegivelException("O arquivo não é um PDF que eu consiga abrir.", erro);
        }

        var texto = string.Join('\n', paginas.SelectMany(p => p).Select(l => l.Trecho.Normal));
        var sexo = Padroes.Sexo(texto);
        var itens = paginas.SelectMany((linhas, i) => LerPagina(linhas, i + 1, sexo)).ToList();
        return new(texto.Length > 0, Padroes.DataDeColeta(texto), Padroes.DataDeEmissao(texto), Padroes.DataDeNascimento(texto),
            sexo, DuvidarDeRepetidos(itens));
    }

    private sealed record NomeAchado(int Linha, double Esquerda, double Direita, string Codigo, string Nome);

    private static IEnumerable<ItemLido> LerPagina(List<Linha> linhas, int pagina, string? sexo)
    {
        var nomes = linhas.SelectMany(NomesNa).ToList();
        foreach (var nome in nomes)
        {
            if (LerItem(Redondeza(linhas, nomes, nome), nome, pagina, sexo) is { } item) yield return item;
        }
    }

    private static IEnumerable<NomeAchado> NomesNa(Linha linha, int indice)
    {
        var trecho = linha.Trecho;
        var achados = Vocabulario.Nome.Matches(trecho.Normal).Select(m => m.Groups["nome"]).ToList();
        for (var i = 0; i < achados.Count; i++)
        {
            var g = achados[i];
            var fim = i + 1 < achados.Count ? trecho.LetraEm(achados[i + 1].Index)!.StartBaseLine.X : double.MaxValue;
            yield return new(indice, trecho.LetraEm(g.Index)!.StartBaseLine.X, fim, Vocabulario.CodigoDe(g.Value),
                trecho.Original.Substring(g.Index, g.Length));
        }
    }

    /// <summary>O resto da linha do nome e as linhas logo abaixo, até aparecer outro exame.</summary>
    private static Trecho Redondeza(List<Linha> linhas, List<NomeAchado> nomes, NomeAchado nome)
    {
        var inicio = linhas[nome.Linha];
        var daLinha = inicio.Entre(nome.Esquerda, nome.Direita);
        var trecho = new Trecho();
        Copiar(daLinha, nome.Nome.Length, trecho);

        for (var i = nome.Linha + 1; i < linhas.Count; i++)
        {
            var linha = linhas[i];
            var outroExame = nomes.Any(n => n.Linha == i && n.Esquerda >= nome.Esquerda - 1 && n.Esquerda < nome.Direita);
            if (outroExame || inicio.Base - linha.Base > inicio.Altura * AlcanceAbaixo) break;
            trecho.Acrescentar("\n", null);
            Copiar(linha.Entre(nome.Esquerda - 1, nome.Direita), 0, trecho);
        }

        return trecho;
    }

    private static void Copiar(Trecho origem, int inicio, Trecho destino)
    {
        for (var i = inicio; i < origem.Tamanho; i++) destino.Acrescentar(origem.Original[i].ToString(), origem.LetraEm(i));
    }

    private static ItemLido? LerItem(Trecho trecho, NomeAchado nome, int pagina, string? sexo)
    {
        if (EscolherResultado(trecho.Normal) is not { } resultado) return null;

        var (valor, unidade) = resultado;
        var duvidas = new List<string>();
        var fim = valor.Index + valor.Length;
        string? unidadeImpressa = null;
        if (unidade is null)
        {
            duvidas.Add("não achei a unidade ao lado do valor");
        }
        else
        {
            unidadeImpressa = trecho.Original.Substring(unidade.Index, unidade.Length);
            fim = unidade.Index + unidade.Length;
            if (!Vocabulario.UnidadeCombina(nome.Codigo, unidade.Value)) duvidas.Add("a unidade não é comum para este exame");
        }

        var (referencia, minimo, maximo) = LerReferencia(trecho, fim, sexo);
        if (minimo is null && maximo is null)
            duvidas.Add(referencia is null ? "não achei o valor de referência" : "não entendi o valor de referência");
        if (minimo > maximo) duvidas.Add("os limites da referência estão invertidos");

        var operador = valor.Groups["menor"].Success ? "<" : valor.Groups["maior"].Success ? ">" : "=";
        return new(nome.Codigo, nome.Nome, trecho.Original.Substring(valor.Index, valor.Length), operador,
            Padroes.Converter(valor.Groups["numero"].Value), unidadeImpressa, referencia, minimo, maximo, pagina,
            trecho.PosicaoDe(valor.Index, valor.Length), duvidas.Count == 0 ? Confianca.Alta : Confianca.Baixa, duvidas);
    }

    /// <summary>
    /// O resultado é o primeiro número com unidade ao lado. Ficam de fora a faixa de referência e o número
    /// seguido de data entre parênteses, que é o resultado de um exame anterior.
    /// </summary>
    private static (Match Valor, Group? Unidade)? EscolherResultado(string texto)
    {
        var intervalos = Padroes.Intervalo.Matches(texto);
        (Match, Group?)? semUnidade = null;
        foreach (Match valor in Padroes.Valor.Matches(texto))
        {
            var fim = valor.Index + valor.Length;
            if (intervalos.Any(i => valor.Index < i.Index + i.Length && i.Index < fim)) continue;
            if (Padroes.DataEntreParenteses.IsMatch(texto, fim) || DepoisDeReferencia(texto, valor.Index)) continue;

            var unidade = Padroes.UnidadeLogoDepois.Match(texto, fim);
            if (unidade.Success) return (valor, unidade.Groups["unidade"]);
            semUnidade ??= (valor, null);
        }

        return semUnidade;
    }

    private static bool DepoisDeReferencia(string texto, int indice)
    {
        var inicioDaLinha = texto.LastIndexOf('\n', Math.Max(indice - 1, 0)) + 1;
        return Padroes.RotuloDeReferencia.IsMatch(texto[inicioDaLinha..indice]);
    }

    private static (string? Texto, decimal? Minimo, decimal? Maximo) LerReferencia(Trecho trecho, int depoisDe, string? sexo)
    {
        var resto = trecho.Normal[depoisDe..];
        int inicio, tamanho;
        if (Padroes.RotuloDeReferencia.Match(resto) is { Success: true } rotulo)
        {
            inicio = rotulo.Index + rotulo.Length;
            var fimDaLinha = resto.IndexOf('\n', inicio);
            tamanho = (fimDaLinha < 0 ? resto.Length : fimDaLinha) - inicio;
        }
        else if (PrimeiraFaixa(resto) is { } faixa)
        {
            (inicio, tamanho) = (faixa.Index, faixa.Length);
        }
        else
        {
            return (null, null, null);
        }

        var impressa = trecho.Original.Substring(depoisDe + inicio, tamanho).Trim();
        var (minimo, maximo) = Limites(resto.Substring(inicio, tamanho), sexo);
        return (impressa, minimo, maximo);
    }

    private static (decimal?, decimal?) Limites(string referencia, string? sexo)
    {
        var mulheres = Padroes.Mulheres.Match(referencia);
        var homens = Padroes.Homens.Match(referencia);
        if (mulheres.Success || homens.Success)
        {
            var (meu, outro) = sexo switch
            {
                "feminino" => (mulheres, homens),
                "masculino" => (homens, mulheres),
                _ => (Match.Empty, Match.Empty),
            };
            if (!meu.Success) return (null, null);
            var fim = outro.Success && outro.Index > meu.Index ? outro.Index : referencia.Length;
            referencia = referencia[meu.Index..fim];
        }

        return PrimeiraFaixa(referencia) is { } faixa ? (Numero(faixa, "min"), Numero(faixa, "max")) : (null, null);

        static decimal? Numero(Match m, string grupo) => m.Groups[grupo].Success ? Padroes.Converter(m.Groups[grupo].Value) : null;
    }

    private static Match? PrimeiraFaixa(string texto)
    {
        if (Padroes.Intervalo.Match(texto) is { Success: true } intervalo) return intervalo;
        return Padroes.Limite.Match(texto) is { Success: true } limite ? limite : null;
    }

    private static List<ItemLido> DuvidarDeRepetidos(List<ItemLido> itens)
    {
        var repetidos = itens.GroupBy(i => i.Codigo).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        return [.. itens.Select(i => repetidos.Contains(i.Codigo)
            ? i with { Confianca = Confianca.Baixa, Duvidas = [.. i.Duvidas, "o exame aparece mais de uma vez no laudo"] }
            : i)];
    }
}

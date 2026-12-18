using System.Text.RegularExpressions;

namespace FioClinico.Leitura;

/// <param name="UltimaLinha">Última linha usada, contando a partir da linha do nome do exame.</param>
internal sealed record Referencia(string Texto, decimal? Minimo, decimal? Maximo, bool VariasFaixas, int UltimaLinha)
{
    /// <summary>Procura depois do resultado, depois nas linhas de baixo e, por último, antes do resultado.</summary>
    public static Referencia? Procurar(List<Trecho> trechos, int linha, int depoisDe, string? sexo)
    {
        if (Na(trechos, linha, depoisDe, trechos[linha].Tamanho, sexo) is { } naLinha) return naLinha;
        for (var i = linha + 1; i < trechos.Count; i++)
        {
            if (!DeReferencia(trechos[i].Normal)) continue;
            if (Na(trechos, i, 0, trechos[i].Tamanho, sexo) is { } abaixo) return abaixo;
        }

        return Na(trechos, linha, 0, depoisDe, sexo);
    }

    public static Match? PrimeiraFaixa(string texto)
    {
        if (Padroes.Intervalo.Match(texto) is { Success: true } intervalo) return intervalo;
        return Padroes.Limite.Match(texto) is { Success: true } limite ? limite : null;
    }

    private static Referencia? Na(List<Trecho> trechos, int linha, int inicio, int fim, string? sexo)
    {
        // Resultado antigo com data, como "inferior a 0,01 (15/06/2025)", não é referência. Os espaços mantêm as posições.
        var linhaInteira = Padroes.ResultadoComData.Replace(trechos[linha].Normal, m => new string(' ', m.Length));
        var texto = linhaInteira[inicio..fim];
        var rotulo = Padroes.RotuloDeReferencia.Match(texto);
        if (rotulo.Success) inicio += rotulo.Index + rotulo.Length;
        else if (PrimeiraFaixa(texto) is null) return null;

        // As faixas podem continuar nas linhas seguintes: uma para mulheres, outra para homens.
        var original = trechos[linha].Original[inicio..fim];
        var normal = linhaInteira[inicio..fim];
        var ultima = linha;
        var limites = Limites(normal, sexo);
        while (limites is (null, null) && ultima + 1 < trechos.Count && DeReferencia(trechos[ultima + 1].Normal))
        {
            ultima++;
            original += "\n" + trechos[ultima].Original;
            normal += "\n" + trechos[ultima].Normal;
            limites = Limites(normal, sexo);
        }

        var temSexo = Padroes.Mulheres.IsMatch(normal) || Padroes.Homens.IsMatch(normal);
        var faixas = Padroes.Intervalo.Count(normal) + Padroes.Limite.Count(Padroes.Intervalo.Replace(normal, " "));
        if (!rotulo.Success && !temSexo && faixas == 1 && PrimeiraFaixa(normal) is { } so) original = original.Substring(so.Index, so.Length);
        return new(original.Replace('\t', ' ').Trim(), limites.Item1, limites.Item2, !temSexo && faixas > 1, ultima);
    }

    /// <summary>Linha que só fala de referência: tem o rótulo, ou a faixa abre a linha ou vem depois de "Adultos:".</summary>
    private static bool DeReferencia(string texto)
    {
        if (Padroes.RotuloDeReferencia.IsMatch(texto)) return true;
        return PrimeiraFaixa(texto) is { } faixa && Padroes.AntesDeFaixa.IsMatch(texto[..faixa.Index]);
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
}

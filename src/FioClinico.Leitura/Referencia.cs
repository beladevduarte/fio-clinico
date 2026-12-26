using System.Text.RegularExpressions;

namespace FioClinico.Leitura;

/// <param name="UltimaLinha">Última linha usada, contando a partir da linha do nome do exame.</param>
internal sealed record Referencia(string Texto, decimal? Minimo, decimal? Maximo, bool VariasFaixas, int UltimaLinha)
{
    /// <summary>Procura na linha do resultado, depois dele e antes dele, e só então nas linhas de baixo.</summary>
    public static Referencia? Procurar(List<Trecho> trechos, int linha, int inicioDoResultado, int fimDoResultado, string? sexo, bool pontoDecimal)
    {
        if (Na(trechos, linha, fimDoResultado, trechos[linha].Tamanho, sexo, pontoDecimal) is { } depois) return depois;
        if (Na(trechos, linha, 0, inicioDoResultado, sexo, pontoDecimal) is { } antes) return antes;
        for (var i = linha + 1; i < trechos.Count; i++)
        {
            if (!DeReferencia(trechos[i].Normal)) continue;
            if (Na(trechos, i, 0, trechos[i].Tamanho, sexo, pontoDecimal) is { } abaixo) return abaixo;
        }

        return null;
    }

    /// <summary>Tabela com uma coluna para o mínimo e outra para o máximo. Lado sem limite costuma vir com traço.</summary>
    public static Referencia? EmColunas(Trecho trecho, Cabecalho? cabecalho, bool pontoDecimal)
    {
        if (cabecalho is not { SeparaLimites: true }) return null;
        var numeros = Padroes.Valor.Matches(trecho.Normal)
            .Select(m => (Match: m, Coluna: cabecalho.ColunaDe(trecho.PosicaoDe(m.Index, m.Length)))).ToList();
        var (minimo, maximo) = (Na(TipoDeColuna.Minimo), Na(TipoDeColuna.Maximo));
        if (minimo is null && maximo is null) return null;
        return new($"{Texto(minimo)} {Texto(maximo)}", Valor(minimo), Valor(maximo), false, 0);

        Match? Na(TipoDeColuna coluna) => numeros.Where(n => n.Coluna == coluna).Select(n => n.Match).FirstOrDefault();
        string Texto(Match? m) => m is null ? "-" : trecho.Original.Substring(m.Index, m.Length);
        decimal? Valor(Match? m) => m is null ? null : Padroes.Converter(m.Groups["numero"].Value, pontoDecimal);
    }

    public static Match? PrimeiraFaixa(string texto)
    {
        if (Padroes.Intervalo.Match(texto) is { Success: true } intervalo) return intervalo;
        return Padroes.Limite.Match(texto) is { Success: true } limite ? limite : null;
    }

    private static Referencia? Na(List<Trecho> trechos, int linha, int inicio, int fim, string? sexo, bool pontoDecimal)
    {
        var linhaInteira = Limpar(trechos[linha].Normal);
        var texto = linhaInteira[inicio..fim];
        var rotulo = Padroes.RotuloDeReferencia.Match(texto);
        if (rotulo.Success) inicio += rotulo.Index + rotulo.Length;
        else if (PrimeiraFaixa(texto) is null) return null;

        // As faixas podem continuar nas linhas seguintes: uma para mulheres, outra para homens.
        var original = trechos[linha].Original[inicio..fim];
        var normal = linhaInteira[inicio..fim];
        var ultima = linha;
        var limites = Limites(normal, sexo, pontoDecimal);
        while (limites is (null, null) && ultima + 1 < trechos.Count && DeReferencia(trechos[ultima + 1].Normal))
        {
            ultima++;
            original += "\n" + trechos[ultima].Original;
            normal += "\n" + Limpar(trechos[ultima].Normal);
            limites = Limites(normal, sexo, pontoDecimal);
        }

        var temSexo = Padroes.Mulheres.IsMatch(normal) || Padroes.Homens.IsMatch(normal) || Padroes.LetraDeSexo.IsMatch(normal);
        var faixas = Padroes.Intervalo.Count(normal) + Padroes.Limite.Count(Padroes.Intervalo.Replace(normal, " "));
        if (!rotulo.Success && !temSexo && faixas == 1 && PrimeiraFaixa(normal) is { } so) original = original.Substring(so.Index, so.Length);
        return new(original.Replace('\t', ' ').Trim(), limites.Item1, limites.Item2, !temSexo && faixas > 1, ultima);
    }

    /// <summary>Apaga resultado antigo com data e idade. Os espaços no lugar mantêm as posições.</summary>
    private static string Limpar(string texto)
    {
        texto = Padroes.ResultadoComData.Replace(texto, m => new string(' ', m.Length));
        return Padroes.Idade.Replace(texto, m => new string(' ', m.Length));
    }

    /// <summary>Linha que só fala de referência: tem o rótulo, ou a faixa abre a linha ou vem depois de "Adultos:".</summary>
    private static bool DeReferencia(string texto)
    {
        texto = Limpar(texto);
        if (Padroes.RotuloDeReferencia.IsMatch(texto)) return true;
        return PrimeiraFaixa(texto) is { } faixa && Padroes.AntesDeFaixa.IsMatch(texto[..faixa.Index]);
    }

    private static (decimal?, decimal?) Limites(string referencia, string? sexo, bool pontoDecimal)
    {
        var mulheres = Padroes.Mulheres.Match(referencia);
        var homens = Padroes.Homens.Match(referencia);
        if (!mulheres.Success && !homens.Success && Padroes.LetraDeSexo.Matches(referencia) is { Count: > 0 } letras)
        {
            // Um "M:" sozinho pode ser qualquer um dos dois: melhor não escolher.
            var (h, m, f) = (Letra("h"), Letra("m"), Letra("f"));
            (mulheres, homens) = h.Success ? (m.Success ? m : f, h) : f.Success ? (f, m) : (Match.Empty, Match.Empty);
            if (!mulheres.Success && !homens.Success) return (null, null);

            Match Letra(string letra) => letras.FirstOrDefault(l => l.Groups["letra"].Value == letra) ?? Match.Empty;
        }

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

        decimal? Numero(Match m, string grupo) => m.Groups[grupo].Success ? Padroes.Converter(m.Groups[grupo].Value, pontoDecimal) : null;
    }
}

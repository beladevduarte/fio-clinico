using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace FioClinico.Leitura;

/// <summary>
/// Lê um laudo em PDF com texto, por regras e sem IA. Não sabe de que laboratório o laudo é: procura nomes
/// de exames conhecidos e, perto de cada um, o resultado, a unidade e a referência. O que parece resultado
/// e não foi lido volta em <see cref="LaudoLido.NaoLidos"/>, para a pessoa saber que falta alguma coisa.
/// </summary>
public static class Leitor
{
    // Um exame pode ocupar várias linhas, desde que sejam próximas umas das outras.
    private const double VaoEntreLinhas = 2.0;
    private const int MaximoDeLinhas = 9;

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
        var (sexo, coleta, emissao) = (Padroes.Sexo(texto), Padroes.DataDeColeta(texto), Padroes.DataDeEmissao(texto));
        var nascimento = Padroes.DataDeNascimento(texto, coleta ?? emissao ?? DateOnly.FromDateTime(DateTime.Today));
        // Títulos lado a lado, "Nascimento  Coleta", levam os dois campos à mesma data. Melhor não saber do que errar.
        if (coleta == nascimento) coleta = null;
        if (emissao == nascimento) emissao = null;
        var lidas = paginas.Select((linhas, i) => LerPagina(linhas, i + 1, sexo, coleta)).ToList();
        var itens = DuvidarDeRepetidos([.. lidas.SelectMany(p => p.Itens)]);

        // O nome do exame também aparece em título de seção. Só falta de verdade se não foi lido em lugar nenhum.
        var codigos = itens.Select(i => i.Codigo).ToHashSet();
        var naoLidos = lidas.SelectMany(p => p.NaoLidos).Where(n => n.Codigo is null || !codigos.Contains(n.Codigo)).ToList();
        return new(texto.Length > 0, coleta, emissao, nascimento, sexo, itens, naoLidos);
    }

    /// <param name="Esquerda">Começo do título, que pode ser "Dosagem de" antes do nome.</param>
    /// <param name="FimNoTexto">Quantos caracteres o título ocupa, até o fim do nome.</param>
    private sealed record NomeAchado(int Linha, double Esquerda, double Direita, string Codigo, string Nome, int FimNoTexto);

    private sealed record Candidato(Match Numero, Group? Unidade, Posicao Posicao, TipoDeColuna Coluna)
    {
        public bool ELimite => Numero.Groups["menor"].Success || Numero.Groups["maior"].Success;
    }

    private static (List<ItemLido> Itens, List<NaoLido> NaoLidos) LerPagina(List<Linha> linhas, int pagina, string? sexo, DateOnly? coleta)
    {
        var cabecalhos = new Cabecalho?[linhas.Count];
        var vigente = new Cabecalho?[linhas.Count];
        for (var i = 0; i < linhas.Count; i++)
        {
            cabecalhos[i] = Cabecalho.De(linhas[i].Trecho, coleta);
            vigente[i] = cabecalhos[i] ?? (i > 0 ? vigente[i - 1] : null);
        }

        var nomes = linhas.SelectMany(NomesNa).ToList();
        var itens = new List<ItemLido>();
        var naoLidos = new List<NaoLido>();
        var usadas = new HashSet<int>();
        foreach (var nome in nomes)
        {
            var trechos = Redondeza(linhas, cabecalhos, nomes, nome);
            if (LerItem(trechos, vigente[nome.Linha], nome, pagina, sexo) is var (item, ate))
            {
                itens.Add(item);
                for (var i = 0; i <= ate; i++) usadas.Add(nome.Linha + i);
            }
            else
            {
                naoLidos.Add(new(nome.Nome, pagina, "achei o nome do exame, mas não o resultado", nome.Codigo));
                usadas.Add(nome.Linha);
            }
        }

        for (var i = 0; i < linhas.Count; i++)
        {
            if (usadas.Contains(i) || cabecalhos[i] is not null) continue;
            var semNome = ResultadoSemNome(linhas[i].Trecho.Normal);
            if (!semNome && !PareceResultado(linhas[i].Trecho.Normal)) continue;

            // "Resultado: 30 mg/dL" sozinho não diz de que exame é. A linha de cima costuma dizer.
            var acima = semNome && i > 0 && !usadas.Contains(i - 1) ? linhas[i - 1].Trecho.Original + " " : "";
            naoLidos.Add(new((acima + linhas[i].Trecho.Original).Replace('\t', ' '), pagina, "parece um resultado, mas não reconheci o exame", null));
        }

        return (itens, naoLidos);
    }

    private static IEnumerable<NomeAchado> NomesNa(Linha linha, int indice)
    {
        var trecho = linha.Trecho;
        var achados = Vocabulario.Nome.Matches(trecho.Normal)
            .Select(m => (Nome: m.Groups["nome"], Inicio: m.Index + m.Length - m.Value.TrimStart().Length)).ToList();
        for (var i = 0; i < achados.Count; i++)
        {
            var (g, inicio) = achados[i];
            var fim = i + 1 < achados.Count ? trecho.LetraEm(achados[i + 1].Inicio)!.StartBaseLine.X : double.MaxValue;
            yield return new(indice, trecho.LetraEm(inicio)!.StartBaseLine.X, fim, Vocabulario.CodigoDe(g.Value),
                trecho.Original.Substring(g.Index, g.Length), g.Index + g.Length - inicio);
        }
    }

    /// <summary>O resto da linha do nome e as linhas logo abaixo, até começar outro exame ou outra tabela.</summary>
    private static List<Trecho> Redondeza(List<Linha> linhas, Cabecalho?[] cabecalhos, List<NomeAchado> nomes, NomeAchado nome)
    {
        var trechos = new List<Trecho> { linhas[nome.Linha].Entre(nome.Esquerda, nome.Direita).APartirDe(nome.FimNoTexto) };
        var resultados = Contar(trechos[0]);
        for (var i = nome.Linha + 1; i < linhas.Count && trechos.Count < MaximoDeLinhas; i++)
        {
            var (linha, anterior) = (linhas[i], linhas[i - 1]);
            if (anterior.Base - linha.Base > Math.Max(anterior.Altura, linha.Altura) * VaoEntreLinhas) break;
            if (cabecalhos[i] is not null || nomes.Any(n => n.Linha == i && n.Esquerda >= nome.Esquerda - 1 && n.Esquerda < nome.Direita)) break;

            var trecho = linha.Entre(nome.Esquerda - 1, nome.Direita);
            resultados += Contar(trecho);
            if (resultados > 1 || PareceResultado(trecho.Normal)) break;
            trechos.Add(trecho);
        }

        return trechos;

        // Um segundo "Resultado" já é de outro exame, que a leitura não reconheceu pelo nome.
        static int Contar(Trecho trecho) => Padroes.RotuloDeResultado.Count(trecho.Normal);
    }

    private static (ItemLido Item, int UltimaLinha)? LerItem(
        List<Trecho> trechos, Cabecalho? cabecalho, NomeAchado nome, int pagina, string? sexo)
    {
        for (var linha = 0; linha < trechos.Count; linha++)
        {
            // Sem isto, o limite da referência passaria por resultado do exame que não foi feito.
            if (Padroes.SemResultado.IsMatch(trechos[linha].Normal)) return null;
            var candidatos = Candidatos(trechos[linha], cabecalho, linha == 0);
            if (candidatos.Count == 0) continue;

            var trecho = trechos[linha];
            var duvidas = new List<string>();
            var escolhido = Escolher(candidatos, nome.Codigo, duvidas);
            var numero = escolhido.Numero;

            var unidade = escolhido.Unidade is { } aoLado
                ? trecho.Original.Substring(aoLado.Index, aoLado.Length)
                : UnidadeEmOutroLugar(trechos, nome.Codigo);
            if (unidade is null) duvidas.Add("não achei a unidade");
            else if (!Vocabulario.UnidadeCombina(nome.Codigo, Normalizacao.Normalizar(unidade))) duvidas.Add("a unidade não é comum para este exame");

            if (trechos.Any(t => Padroes.MaterialUrina.IsMatch(t.Normal))) duvidas.Add("o material parece ser urina, e não sangue");

            var pontoDecimal = Vocabulario.PontoEDecimal(nome.Codigo, unidade is null ? null : Normalizacao.Normalizar(unidade));
            var fim = escolhido.Unidade is { } u ? u.Index + u.Length : numero.Index + numero.Length;
            var referencia = (linha == 0 ? Referencia.EmColunas(trecho, cabecalho, pontoDecimal) : null)
                ?? Referencia.Procurar(trechos, linha, numero.Index, fim, sexo, pontoDecimal);
            if (referencia is null) duvidas.Add("não achei o valor de referência");
            else if (referencia.Minimo is null && referencia.Maximo is null) duvidas.Add("não entendi o valor de referência");
            else if (referencia.Minimo > referencia.Maximo) duvidas.Add("os limites da referência estão invertidos");
            if (referencia is { VariasFaixas: true }) duvidas.Add("a referência tem mais de uma faixa");

            var operador = numero.Groups["menor"].Success ? "<" : numero.Groups["maior"].Success ? ">" : "=";
            var item = new ItemLido(nome.Codigo, nome.Nome, trecho.Original.Substring(numero.Index, numero.Length), operador,
                Padroes.Converter(numero.Groups["numero"].Value, pontoDecimal), unidade, referencia?.Texto, referencia?.Minimo, referencia?.Maximo,
                pagina, escolhido.Posicao, duvidas.Count == 0 ? Confianca.Alta : Confianca.Baixa, duvidas);
            return (item, Math.Max(linha, referencia?.UltimaLinha ?? 0));
        }

        return null;
    }

    /// <summary>Os números da linha que podem ser o resultado: nem referência, nem resultado anterior.</summary>
    private static List<Candidato> Candidatos(Trecho trecho, Cabecalho? cabecalho, bool linhaDoNome)
    {
        var texto = trecho.Normal;
        var candidatos = new List<Candidato>();
        foreach (var numero in NumerosSoltos(texto))
        {
            var antes = texto[..numero.Index];
            if (Padroes.RotuloDeReferencia.IsMatch(antes)) continue;
            // Abaixo do nome, o número precisa abrir a linha ou vir depois de "Resultado".
            if (!linhaDoNome && !Padroes.AntesDeResultado.IsMatch(antes)) continue;

            var posicao = trecho.PosicaoDe(numero.Index, numero.Length);
            var coluna = linhaDoNome && cabecalho is not null ? cabecalho.ColunaDe(posicao) : TipoDeColuna.Outra;
            if (coluna is not (TipoDeColuna.Outra or TipoDeColuna.Atual)) continue;

            var candidato = new Candidato(numero, UnidadeDepois(texto, numero), posicao, coluna);
            // "201 ... inferior a 190 mg/dL": o limite que vem depois de um número é a referência.
            if (candidato.ELimite && candidatos.Count > 0) continue;
            candidatos.Add(candidato);
        }

        return candidatos;
    }

    private static Candidato Escolher(List<Candidato> candidatos, string codigo, List<string> duvidas)
    {
        var combinam = candidatos.Where(c => c.Unidade is not null && Vocabulario.UnidadeCombina(codigo, c.Unidade.Value)).ToList();
        if (combinam.Count == 0) combinam = [.. candidatos.Where(c => c.Coluna == TipoDeColuna.Atual)];
        // Leucócitos vêm com "100 %" antes da contagem: unidade de outra coisa tira o número da disputa.
        if (combinam.Count == 0) combinam = [.. candidatos.Where(c => c.Unidade is null)];
        if (combinam.Count == 0) combinam = candidatos;
        if (combinam.Count > 1) duvidas.Add("há mais de um número que pode ser o resultado");
        return combinam[0];
    }

    /// <summary>Unidade junto do nome, numa coluna própria ou no fim da referência. Só vale se não houver outra diferente.</summary>
    private static string? UnidadeEmOutroLugar(List<Trecho> trechos, string codigo)
    {
        var achadas = trechos
            .SelectMany(t => Padroes.UnidadeSolta.Matches(t.Normal).Select(m => m.Groups["unidade"])
                .Where(g => Vocabulario.UnidadeCombina(codigo, g.Value))
                .Select(g => (Normal: g.Value, Original: t.Original.Substring(g.Index, g.Length))))
            .ToList();
        return achadas.Select(a => a.Normal).Distinct().Count() == 1 ? achadas[0].Original : null;
    }

    private static IEnumerable<Match> NumerosSoltos(string texto)
    {
        var intervalos = Padroes.Intervalo.Matches(texto);
        return Padroes.Valor.Matches(texto).Where(n =>
            !intervalos.Any(i => n.Index < i.Index + i.Length && i.Index < n.Index + n.Length)
            && !Padroes.DataEntreParenteses.IsMatch(texto, n.Index + n.Length));
    }

    private static Group? UnidadeDepois(string texto, Match numero) =>
        Padroes.UnidadeLogoDepois.Match(texto, numero.Index + numero.Length) is { Success: true } m ? m.Groups["unidade"] : null;

    /// <summary>"Resultado: 30 mg/dL", sem dizer na mesma linha de que exame é.</summary>
    private static bool ResultadoSemNome(string texto) =>
        Padroes.RotuloDeResultado.IsMatch(texto)
        && NumerosSoltos(texto).Any(n => Padroes.AntesDeResultado.IsMatch(texto[..n.Index]) && UnidadeDepois(texto, n) is not null);

    /// <summary>Linha que começa com um nome e traz número e, em qualquer ordem, unidade ou faixa de referência.</summary>
    private static bool PareceResultado(string texto)
    {
        if (Padroes.LinhaDeApoio.IsMatch(texto)) return false;
        var numero = NumerosSoltos(texto).FirstOrDefault(n => !n.Groups["menor"].Success && !n.Groups["maior"].Success
            && !Padroes.RotuloDeReferencia.IsMatch(texto[..n.Index]));
        if (numero is null || !texto[..numero.Index].Any(char.IsLetter) || Padroes.AntesDeResultado.IsMatch(texto[..numero.Index])) return false;
        return UnidadeDepois(texto, numero) is not null
            || Referencia.PrimeiraFaixa(texto[(numero.Index + numero.Length)..]) is not null
            || Padroes.Intervalo.IsMatch(texto[..numero.Index]);
    }

    private static List<ItemLido> DuvidarDeRepetidos(List<ItemLido> itens)
    {
        var repetidos = itens.GroupBy(i => i.Codigo).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        return [.. itens.Select(i => repetidos.Contains(i.Codigo)
            ? i with { Confianca = Confianca.Baixa, Duvidas = [.. i.Duvidas, "o exame aparece mais de uma vez no laudo"] }
            : i)];
    }
}

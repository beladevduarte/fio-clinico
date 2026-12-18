namespace FioClinico.Laudos;

/// <summary>Como um laboratório escreve um exame: outro nome, outra unidade, outra escala.</summary>
public sealed record Escrita(string Nome, string Unidade, decimal Fator, int Casas);

/// <summary>Uma medida já convertida para o jeito de escrever de um laboratório.</summary>
public sealed record Impresso(
    string Nome, string Valor, string Operador, decimal ValorNumerico, string Unidade, string Referencia, Faixa Faixa);

/// <summary>
/// Um laboratório inventado e o desenho do laudo dele. Cada modelo existe para trazer uma dificuldade
/// diferente de leitura, descrita na própria classe.
/// </summary>
public abstract class Modelo
{
    protected const decimal Margem = 42m;
    protected const decimal Direita = PaginaPdf.LarguraA4 - Margem;
    public const string Aviso = "DOCUMENTO FICTÍCIO - SEM VALOR CLÍNICO";

    public abstract string Id { get; }
    public abstract string Laboratorio { get; }
    protected abstract Cor Destaque { get; }

    protected abstract void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens);

    protected virtual Escrita EscritaDe(Analito analito) => new(analito.Nome, analito.Unidade, 1m, analito.Casas);

    protected virtual string EscreverLimite(string valor) => $"inferior a {valor}";

    protected virtual string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"{Formato.Numero(min, casas)} a {Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"superior a {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"inferior a {Formato.Numero(max, casas)}",
        _ => throw new ArgumentException("Faixa sem limites", nameof(faixa)),
    };

    public (DocumentoPdf Pdf, Gabarito Gabarito) Montar(Laudo laudo)
    {
        var pdf = new DocumentoPdf($"Laudo fictício {laudo.Id}");
        var itens = new List<ItemGabarito>();
        Desenhar(laudo, pdf, itens);

        foreach (var pagina in pdf.Paginas)
        {
            pagina.Texto(Margem, 24, Aviso, Fonte.Negrito, 8, new(0.7m, 0.1m, 0.1m));
            pagina.Texto(Direita, 24, $"Página {pagina.Numero} de {pdf.Paginas.Count}", tamanho: 8, cor: Cor.Cinza, aDireita: true);
        }

        var paciente = laudo.Paciente;
        return (pdf, new Gabarito(1, $"{laudo.Id}.pdf", Laboratorio, paciente.Nome, paciente.Nascimento,
            paciente.Sexo.ToString().ToLowerInvariant(), laudo.Coleta, laudo.Emissao, pdf.Paginas.Count, itens));
    }

    protected Impresso Imprimir(Medida medida, Sexo sexo)
    {
        var escrita = EscritaDe(medida.Analito);
        var faixa = Converter(medida.Analito.FaixaPara(sexo), escrita);
        var valor = Math.Round(medida.Valor * escrita.Fator, escrita.Casas, MidpointRounding.AwayFromZero);
        var numero = Formato.Numero(valor, escrita.Casas);
        return new(escrita.Nome, medida.AbaixoDoLimite ? EscreverLimite(numero) : numero, medida.AbaixoDoLimite ? "<" : "=",
            valor, escrita.Unidade, EscreverFaixa(faixa, escrita.Casas), faixa);
    }

    protected string FaixaDe(Analito analito, Sexo sexo)
    {
        var escrita = EscritaDe(analito);
        return EscreverFaixa(Converter(analito.FaixaPara(sexo), escrita), escrita.Casas);
    }

    protected static ItemGabarito Item(Medida medida, Impresso impresso, PaginaPdf pagina, Caixa caixa) =>
        new(medida.Analito.Codigo, impresso.Nome, impresso.Valor, impresso.Operador, impresso.ValorNumerico, impresso.Unidade,
            impresso.Referencia, impresso.Faixa.Minimo, impresso.Faixa.Maximo, pagina.Numero, caixa);

    private static Faixa Converter(Faixa faixa, Escrita escrita) =>
        new(faixa.Minimo * escrita.Fator, faixa.Maximo * escrita.Fator);
}

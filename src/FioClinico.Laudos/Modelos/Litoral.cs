namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Referência em categorias, uma por linha, ao lado do resultado: só a primeira é a faixa normal. As outras
/// trazem números que parecem limites e não são.
/// </summary>
public sealed class Litoral : Modelo
{
    private const decimal FimDaPagina = 120m;

    public override string Id => "litoral";
    public override string Laboratorio => "Litoral Exemplo Análises";
    protected override Cor Destaque => new(0.08m, 0.34m, 0.56m);

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"de {Formato.Numero(min, casas)} a {Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"maior que {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"menor que {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var (p, y) = Abrir(laudo, pdf);
        foreach (var medida in laudo.Medidas)
        {
            if (y < FimDaPagina) (p, y) = Abrir(laudo, pdf);

            var i = Imprimir(medida, laudo.Paciente.Sexo);
            var categorias = Categorias(medida.Analito);
            if (categorias.Length > 0) i = i with { Referencia = $"{categorias[0]}: {i.Referencia} {i.Unidade}" };

            p.Texto(Margem, y, i.Nome, Fonte.Negrito, 10);
            var caixa = p.Texto(250, y, i.Valor, Fonte.Negrito, 10, aDireita: true);
            p.Texto(256, y, i.Unidade);
            p.Texto(340, y, i.Referencia, tamanho: 8);
            foreach (var outra in categorias.Skip(1)) p.Texto(340, y -= 11, outra, tamanho: 8);
            p.Linha(Margem, y - 8, Direita, Cor.Cinza);
            itens.Add(Item(medida, i, p, caixa));
            y -= 26;
        }
    }

    private static string[] Categorias(Analito analito) => analito.Codigo switch
    {
        "GLICOSE" => ["Normal", "Alterada: de 100 a 125 mg/dL", "Elevada: maior que 125 mg/dL"],
        "COLESTEROL_TOTAL" => ["Desejável", "Elevado: maior que 190 mg/dL"],
        "COLESTEROL_LDL" => ["Desejável", "Limítrofe: de 130 a 159 mg/dL", "Alto: maior que 159 mg/dL"],
        "TRIGLICERIDES" => ["Desejável", "Limítrofe: de 150 a 199 mg/dL", "Alto: maior que 199 mg/dL"],
        _ => [],
    };

    private (PaginaPdf Pagina, decimal Y) Abrir(Laudo laudo, DocumentoPdf pdf)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 798, Laboratorio, Fonte.Negrito, 16, Destaque);
        p.Texto(Margem, 776, $"Paciente: {laudo.Paciente.Nome}");
        p.Texto(Margem, 763, $"Nascimento: {Formato.Data(laudo.Paciente.Nascimento)}   Sexo: {laudo.Paciente.Sexo}");
        p.Texto(Direita, 776, $"Coleta: {Formato.Data(laudo.Coleta)}", aDireita: true);
        p.Texto(Direita, 763, $"Emissão: {Formato.Data(laudo.Emissao)}", aDireita: true);
        p.Texto(Direita, 750, $"Atendimento {laudo.Protocolo}", tamanho: 8, aDireita: true);
        p.Linha(Margem, 742, Direita, Destaque);
        return (p, 720m);
    }
}

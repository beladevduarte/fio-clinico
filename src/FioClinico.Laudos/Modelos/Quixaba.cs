namespace FioClinico.Laudos.Modelos;

/// <summary>Texto corrido, sem colunas: "Hemoglobina (Hb) = 13,4 g/dL (VR: 12,0 a 15,5)".</summary>
public sealed class Quixaba : Modelo
{
    public override string Id => "quixaba";
    public override string Laboratorio => "Quixaba Exemplo Análises";
    protected override Cor Destaque => new(0.12m, 0.28m, 0.36m);

    protected override Escrita EscritaDe(Analito analito)
    {
        var nome = analito.Codigo switch
        {
            "HEMOGLOBINA" => "Hemoglobina (Hb)",
            "HEMATOCRITO" => "Hematócrito (Ht)",
            "VCM" => "Volume corpuscular médio (VCM)",
            "COLESTEROL_HDL" => "Colesterol HDL (HDL-C)",
            "COLESTEROL_LDL" => "Colesterol LDL (LDL-C)",
            "TSH" => "Hormônio tireoestimulante (TSH)",
            _ => analito.Nome,
        };
        return base.EscritaDe(analito) with { Nome = nome };
    }

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: null } => $"maior ou igual a {Formato.Numero(min, casas)}",
        { Minimo: null, Maximo: { } max } => $"menor ou igual a {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 798, Laboratorio, Fonte.Negrito, 14, Destaque);
        p.Texto(Margem, 776, $"Nome: {laudo.Paciente.Nome}, sexo {laudo.Paciente.Sexo.ToString().ToLowerInvariant()}, nascimento em {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Margem, 763, $"Coletado em {Formato.Data(laudo.Coleta)} e emitido em {Formato.Data(laudo.Emissao)}, pedido {laudo.Protocolo}");
        p.Linha(Margem, 752, Direita, Destaque);

        var y = 730m;
        foreach (var medida in laudo.Medidas)
        {
            var i = Imprimir(medida, laudo.Paciente.Sexo);
            var nome = p.Texto(Margem, y, $"{i.Nome} =");
            var caixa = p.Texto(Margem + nome.Largura + 3, y, i.Valor, Fonte.Negrito);
            var unidade = p.Texto(caixa.X + caixa.Largura + 3, y, i.Unidade);
            p.Texto(unidade.X + unidade.Largura + 4, y, $"(VR: {i.Referencia})");
            itens.Add(Item(medida, i, p, caixa));
            y -= 18;
        }
    }
}

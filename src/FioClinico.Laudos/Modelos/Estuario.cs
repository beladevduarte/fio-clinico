namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Datas por extenso e contagens em milhares, então o mesmo resultado muda de 7.250 para 7,25.
/// A referência fica embaixo do exame, não ao lado.
/// </summary>
public sealed class Estuario : Modelo
{
    public override string Id => "estuario";
    public override string Laboratorio => "Instituto Exemplo Estuário";
    protected override Cor Destaque => new(0.45m, 0.22m, 0.45m);

    protected override Escrita EscritaDe(Analito analito) => analito.Codigo switch
    {
        "HEMACIAS" => new("Hemácias", "milhões/µL", 1m, 2),
        "LEUCOCITOS" => new("Leucócitos totais", "10³/µL", 0.001m, 2),
        "PLAQUETAS" => new("Plaquetas", "10³/µL", 0.001m, 0),
        "CREATININA" => new("Creatinina sérica", "mg/dL", 1m, 2),
        _ => base.EscritaDe(analito),
    };

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"de {Formato.Numero(min, casas)} até {Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"maior que {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"menor que {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Direita, 792, Laboratorio, Fonte.Negrito, 15, Destaque, aDireita: true);
        p.Texto(Direita, 776, $"Registro {laudo.Protocolo}", tamanho: 8, cor: Cor.Cinza, aDireita: true);
        p.Texto(Margem, 792, laudo.Paciente.Nome, Fonte.Negrito, 11);
        p.Texto(Margem, 776, $"Nascimento: {Formato.DataPorExtenso(laudo.Paciente.Nascimento)}");
        p.Texto(Margem, 762, $"Sexo {laudo.Paciente.Sexo.ToString().ToLowerInvariant()}");
        p.Texto(Margem, 740, $"Material colhido em {Formato.DataPorExtenso(laudo.Coleta)}. Laudo emitido em {Formato.DataPorExtenso(laudo.Emissao)}.");
        p.Linha(Margem, 730, Direita, Destaque);

        var y = 708m;
        foreach (var grupo in laudo.PorGrupo())
        {
            p.Texto(Margem, y, Catalogo.Titulo(grupo.Key).ToUpperInvariant(), Fonte.Negrito, 9, Destaque);
            y -= 18;
            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                p.Texto(Margem, y, i.Nome, tamanho: 10);
                var unidade = p.Texto(Direita, y, i.Unidade, tamanho: 10, aDireita: true);
                var caixa = p.Texto(unidade.X - 4, y, i.Valor, Fonte.Negrito, 10, aDireita: true);
                p.Texto(Margem, y - 11, $"Referência: {i.Referencia}", tamanho: 7.5m, cor: Cor.Cinza);
                itens.Add(Item(medida, i, p, caixa));
                y -= 30;
            }

            y -= 8;
        }
    }
}

namespace FioClinico.Laudos.Modelos;

/// <summary>Mínimo e máximo em colunas separadas, sem "a" nem traço entre eles. Contagens em milhares.</summary>
public sealed class Olinda : Modelo
{
    public override string Id => "olinda";
    public override string Laboratorio => "Olinda Exemplo Laboratório";
    protected override Cor Destaque => new(0.55m, 0.12m, 0.30m);

    protected override Escrita EscritaDe(Analito analito) => analito.Codigo switch
    {
        "LEUCOCITOS" or "PLAQUETAS" => new(analito.Nome, "mil/mm³", 0.001m, analito.Codigo == "PLAQUETAS" ? 0 : 2),
        _ => base.EscritaDe(analito),
    };

    protected override string EscreverFaixa(Faixa faixa, int casas) => $"{Lado(faixa.Minimo, casas)} {Lado(faixa.Maximo, casas)}";

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 800, Laboratorio, Fonte.Negrito, 16, Destaque);
        p.Texto(Margem, 778, laudo.Paciente.Nome, Fonte.Negrito, 10);
        p.Texto(Margem, 764, $"Nasc. {Formato.Data(laudo.Paciente.Nascimento)}   Sexo {laudo.Paciente.Sexo}");
        p.Texto(Direita, 778, $"Coleta em {Formato.Data(laudo.Coleta)}", aDireita: true);
        p.Texto(Direita, 764, $"Emissão em {Formato.Data(laudo.Emissao)}", aDireita: true);

        var y = 734m;
        p.Texto(Margem, y, "Exame", Fonte.Negrito);
        p.Texto(270, y, "Resultado", Fonte.Negrito, aDireita: true);
        p.Texto(290, y, "Unidade", Fonte.Negrito);
        p.Texto(430, y, "Mín.", Fonte.Negrito, aDireita: true);
        p.Texto(500, y, "Máx.", Fonte.Negrito, aDireita: true);
        p.Linha(Margem, y - 5, Direita, Destaque);
        y -= 21;
        foreach (var medida in laudo.Medidas)
        {
            var i = Imprimir(medida, laudo.Paciente.Sexo);
            var limites = i.Referencia.Split(' ');
            p.Texto(Margem, y, i.Nome);
            var caixa = p.Texto(270, y, i.Valor, Fonte.Negrito, aDireita: true);
            p.Texto(290, y, i.Unidade);
            p.Texto(430, y, limites[0], aDireita: true);
            p.Texto(500, y, limites[1], aDireita: true);
            itens.Add(Item(medida, i, p, caixa));
            y -= 17;
        }
    }

    private static string Lado(decimal? limite, int casas) => limite is { } v ? Formato.Numero(v, casas) : "-";
}

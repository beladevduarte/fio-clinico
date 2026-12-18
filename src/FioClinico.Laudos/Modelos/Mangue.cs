namespace FioClinico.Laudos.Modelos;

/// <summary>Unidade entre parênteses junto do nome do exame e asterisco nos valores fora da faixa.</summary>
public sealed class Mangue : Modelo
{
    public override string Id => "mangue";
    public override string Laboratorio => "Mangue Exemplo Patologia Clínica";
    protected override Cor Destaque => new(0.36m, 0.38m, 0.14m);

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"{Formato.Numero(min, casas)} - {Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"acima de {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"até {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(PaginaPdf.LarguraA4 / 2m + 130, 800, Laboratorio, Fonte.Negrito, 15, Destaque, aDireita: true);
        p.Linha(Margem, 788, Direita, Destaque, 1.5m);
        p.Texto(Margem, 770, $"Nome: {laudo.Paciente.Nome}");
        p.Texto(Margem, 756, $"Data de nascimento: {Formato.Data(laudo.Paciente.Nascimento)}   Sexo: {laudo.Paciente.Sexo.ToString()[0]}");
        p.Texto(330, 770, $"Data de coleta: {Formato.Data(laudo.Coleta)}");
        p.Texto(330, 756, $"Data do laudo: {Formato.Data(laudo.Emissao)}");
        p.Texto(Direita, 770, laudo.Protocolo, aDireita: true);

        var y = 724m;
        foreach (var grupo in laudo.PorGrupo())
        {
            p.Retangulo(Margem, y - 5, Direita - Margem, 16, new(0.93m, 0.93m, 0.87m));
            p.Texto(Margem + 5, y, Catalogo.Titulo(grupo.Key), Fonte.Negrito, 9, Destaque);
            p.Texto(300, y, "Resultado", Fonte.Negrito, 8, aDireita: true);
            p.Texto(380, y, "Intervalo de referência", Fonte.Negrito, 8);
            y -= 20;
            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                p.Texto(Margem + 5, y, $"{i.Nome} ({i.Unidade})");
                var caixa = p.Texto(300, y, i.Valor, Fonte.Negrito, aDireita: true);
                if (i.ValorNumerico < i.Faixa.Minimo || i.ValorNumerico > i.Faixa.Maximo) p.Texto(304, y, "*");
                p.Texto(380, y, i.Referencia);
                itens.Add(Item(medida, i, p, caixa));
                y -= 15;
            }

            y -= 12;
        }
    }
}

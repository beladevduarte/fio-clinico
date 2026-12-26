namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Os leucócitos trazem 100% antes do número absoluto, como em todo leucograma. Valor alterado ganha uma
/// palavra ao lado e a unidade fica entre parênteses no fim da linha.
/// </summary>
public sealed class Mirante : Modelo
{
    public override string Id => "mirante";
    public override string Laboratorio => "Mirante Exemplo Medicina Laboratorial";
    protected override Cor Destaque => new(0.50m, 0.30m, 0.08m);

    protected override Escrita EscritaDe(Analito analito)
    {
        var nome = analito.Codigo switch
        {
            "HEMACIAS" => "ERITRÓCITOS",
            "GLICOSE" => "GLICEMIA DE JEJUM",
            "COLESTEROL_HDL" => "HDL COLESTEROL",
            "COLESTEROL_LDL" => "LDL COLESTEROL",
            "TSH" => "TSH ULTRASSENSÍVEL",
            _ => analito.Nome.ToUpperInvariant(),
        };
        return base.EscritaDe(analito) with { Nome = nome };
    }

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 800, Laboratorio, Fonte.Negrito, 14, Destaque);
        p.Texto(Margem, 780, $"Sr(a). {laudo.Paciente.Nome}");
        p.Texto(Margem, 767, $"Nascimento {Formato.Data(laudo.Paciente.Nascimento)}, sexo {laudo.Paciente.Sexo.ToString().ToLowerInvariant()}");
        p.Texto(Direita, 780, $"Data da coleta: {Formato.Data(laudo.Coleta)} 08:15", aDireita: true);
        p.Texto(Direita, 767, $"Data de emissão: {Formato.Data(laudo.Emissao)} 17:30", aDireita: true);
        p.Texto(Direita, 754, $"Prontuário {laudo.Protocolo}", tamanho: 8, aDireita: true);

        var y = 730m;
        foreach (var grupo in laudo.PorGrupo())
        {
            p.Texto(Margem, y, Catalogo.Titulo(grupo.Key).ToUpperInvariant(), Fonte.Negrito, 10, Destaque);
            p.Linha(Margem, y - 5, Direita, Destaque);
            y -= 20;
            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                p.Texto(Margem, y, i.Nome);
                if (medida.Analito == Catalogo.Leucocitos) p.Texto(220, y, "100 %", aDireita: true);
                var caixa = p.Texto(290, y, i.Valor, Fonte.Negrito, aDireita: true);
                if (i.ValorNumerico < i.Faixa.Minimo) p.Texto(298, y, "Baixo", tamanho: 8);
                if (i.ValorNumerico > i.Faixa.Maximo) p.Texto(298, y, "Alto", tamanho: 8);
                p.Texto(350, y, i.Referencia);
                p.Texto(Direita, y, $"({i.Unidade})", tamanho: 8, aDireita: true);
                itens.Add(Item(medida, i, p, caixa));
                y -= 16;
            }

            y -= 12;
        }
    }
}

namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Resultado na última coluna, depois da referência e da unidade. Usa siglas no lugar dos nomes, marca
/// valor alterado com letra e escreve as faixas como "H:" e "M:", em que M é mulher.
/// </summary>
public sealed class Itapua : Modelo
{
    public override string Id => "itapua";
    public override string Laboratorio => "Itapuã Exemplo Laboratórios";
    protected override Cor Destaque => new(0.62m, 0.22m, 0.16m);

    protected override Escrita EscritaDe(Analito analito)
    {
        var nome = analito.Codigo switch
        {
            "HEMOGLOBINA" => "Hb",
            "HEMATOCRITO" => "Ht",
            "LEUCOCITOS" => "Leucometria",
            "PLAQUETAS" => "Plaquetometria",
            "COLESTEROL_HDL" => "HDL",
            "COLESTEROL_LDL" => "LDL",
            _ => analito.Nome,
        };
        return base.EscritaDe(analito) with { Nome = nome };
    }

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 800, Laboratorio.ToUpperInvariant(), Fonte.Negrito, 13, Destaque);
        p.Texto(Margem, 780, $"Paciente: {laudo.Paciente.Nome} ({laudo.Paciente.Sexo.ToString().ToLowerInvariant()})");
        p.Texto(Margem, 767, $"Data de nascimento: {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Direita, 780, $"Data da coleta: {Formato.Data(laudo.Coleta)}", aDireita: true);
        p.Texto(Direita, 767, $"Liberado em: {Formato.Data(laudo.Emissao)}", aDireita: true);
        p.Texto(Direita, 754, $"Registro {laudo.Protocolo}", tamanho: 8, aDireita: true);

        var y = 730m;
        p.Retangulo(Margem, y - 5, Direita - Margem, 16, Destaque);
        p.Texto(Margem + 4, y, "Exame", Fonte.Negrito, 9, Cor.Branco);
        p.Texto(170, y, "Valores de referência", Fonte.Negrito, 9, Cor.Branco);
        p.Texto(370, y, "Unidade", Fonte.Negrito, 9, Cor.Branco);
        p.Texto(520, y, "Resultado", Fonte.Negrito, 9, Cor.Branco, aDireita: true);
        y -= 20;

        foreach (var medida in laudo.Medidas)
        {
            var i = Imprimir(medida, laudo.Paciente.Sexo);
            if (medida.Analito.FaixaDependeDoSexo)
                i = i with { Referencia = $"H: {FaixaDe(medida.Analito, Sexo.Masculino)} / M: {FaixaDe(medida.Analito, Sexo.Feminino)}" };

            p.Texto(Margem + 4, y, i.Nome);
            p.Texto(170, y, i.Referencia);
            p.Texto(370, y, i.Unidade);
            var caixa = p.Texto(520, y, i.Valor, Fonte.Negrito, aDireita: true);
            if (i.ValorNumerico < i.Faixa.Minimo) p.Texto(526, y, "B", Fonte.Negrito);
            if (i.ValorNumerico > i.Faixa.Maximo) p.Texto(526, y, "A", Fonte.Negrito);
            itens.Add(Item(medida, i, p, caixa));
            y -= 17;
        }
    }
}

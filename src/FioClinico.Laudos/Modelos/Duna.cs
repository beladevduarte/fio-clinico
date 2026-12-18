namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Traz o resultado anterior ao lado do atual. A armadilha é pegar o número da coluna errada ou dar
/// ao valor de hoje a data da coleta passada.
/// </summary>
public sealed class Duna : Modelo
{
    private static readonly Cor Branco = new(1, 1, 1);

    public override string Id => "duna";
    public override string Laboratorio => "Duna Exemplo Medicina Laboratorial";
    protected override Cor Destaque => new(0.17m, 0.30m, 0.52m);

    protected override Escrita EscritaDe(Analito analito) => analito.Codigo switch
    {
        "PLAQUETAS" => new("Contagem de plaquetas", "mil/mm³", 0.001m, 0),
        _ => base.EscritaDe(analito),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Retangulo(0, 766, PaginaPdf.LarguraA4, 76, Destaque);
        p.Texto(Margem, 806, Laboratorio, Fonte.Negrito, 16, Branco);
        p.Texto(Margem, 784, $"{laudo.Paciente.Nome}   |   {laudo.Paciente.Sexo}   |   Nasc. {Formato.Data(laudo.Paciente.Nascimento)}", cor: Branco);
        p.Texto(Margem, 744, $"Coleta: {Formato.Data(laudo.Coleta)}", Fonte.Negrito);
        p.Texto(190, 744, $"Emissão: {Formato.Data(laudo.Emissao)}");
        p.Texto(Direita, 744, $"Atendimento {laudo.Protocolo}", aDireita: true);

        var y = 714m;
        p.Retangulo(Margem, y - 6, Direita - Margem, 18, new(0.91m, 0.93m, 0.96m));
        p.Texto(Margem + 6, y, "Exame", Fonte.Negrito, 8);
        p.Texto(240, y, "Atual", Fonte.Negrito, 8, aDireita: true);
        p.Texto(250, y, "Unidade", Fonte.Negrito, 8);
        p.Texto(415, y, "Anterior", Fonte.Negrito, 8, aDireita: true);
        p.Texto(440, y, "Referência", Fonte.Negrito, 8);
        y -= 24;

        foreach (var grupo in laudo.PorGrupo())
        {
            p.Texto(Margem, y, Catalogo.Titulo(grupo.Key), Fonte.Negrito, 10, Destaque);
            y -= 16;
            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                p.Texto(Margem + 6, y, i.Nome);
                var caixa = p.Texto(240, y, i.Valor, Fonte.Negrito, aDireita: true);
                p.Texto(250, y, i.Unidade);
                p.Texto(415, y, Anterior(laudo, medida.Analito), tamanho: 8, cor: Cor.Cinza, aDireita: true);
                p.Texto(440, y, i.Referencia);
                itens.Add(Item(medida, i, p, caixa));
                y -= 15;
            }

            y -= 10;
        }
    }

    private string Anterior(Laudo laudo, Analito analito)
    {
        foreach (var passado in laudo.Anteriores.OrderByDescending(l => l.Coleta))
        {
            if (passado.Medidas.FirstOrDefault(m => m.Analito == analito) is { } medida)
                return $"{Imprimir(medida, laudo.Paciente.Sexo).Valor} ({Formato.Data(passado.Coleta)})";
        }

        return "-";
    }
}

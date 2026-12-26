namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Título no estilo "Dosagem de creatinina", rótulos com pontinhos e os resultados anteriores logo abaixo
/// do atual. A faixa usa "à", erro comum em laudo de verdade.
/// </summary>
public sealed class Nascente : Modelo
{
    private const decimal FimDaPagina = 110m;

    public override string Id => "nascente";
    public override string Laboratorio => "Nascente Exemplo Laboratório";
    protected override Cor Destaque => new(0.20m, 0.24m, 0.50m);

    protected override string EscreverLimite(string valor) => $"menor que {valor}";

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"{Formato.Numero(min, casas)} à {Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"superior à {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"inferior à {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var (p, y) = Abrir(laudo, pdf);
        foreach (var medida in laudo.Medidas)
        {
            if (y < FimDaPagina) (p, y) = Abrir(laudo, pdf);

            var i = Imprimir(medida, laudo.Paciente.Sexo);
            var titulo = medida.Analito.Grupo == Grupo.Hemograma ? i.Nome : $"Dosagem de {i.Nome}";
            p.Texto(Margem, y, titulo, Fonte.Negrito, 10, Destaque);
            p.Texto(Margem, y - 14, "Resultado......:");
            var caixa = p.Texto(125, y - 14, i.Valor, Fonte.Negrito);
            p.Texto(125 + caixa.Largura + 3, y - 14, i.Unidade);
            p.Texto(Margem, y - 26, $"Referência.....: {i.Referencia} {i.Unidade}");

            var antes = laudo.Anteriores
                .SelectMany(l => l.Medidas.Where(m => m.Analito == medida.Analito)
                    .Select(m => $"{Imprimir(m, laudo.Paciente.Sexo).Valor} em {Formato.DataCurta(l.Coleta)}"))
                .ToList();
            if (antes.Count > 0) p.Texto(Margem, y - 38, $"Anteriores.....: {string.Join(", ", antes)}", cor: Cor.Cinza);
            itens.Add(Item(medida, i with { Referencia = $"{i.Referencia} {i.Unidade}" }, p, caixa));
            y -= 62;
        }
    }

    private (PaginaPdf Pagina, decimal Y) Abrir(Laudo laudo, DocumentoPdf pdf)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 798, Laboratorio, Fonte.Negrito, 15, Destaque);
        p.Texto(Margem, 778, $"Paciente......: {laudo.Paciente.Nome}");
        p.Texto(Margem, 766, $"Nascimento....: {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Margem, 754, $"Sexo..........: {laudo.Paciente.Sexo}");
        p.Texto(330, 778, $"Coletado em...: {Formato.Data(laudo.Coleta)}");
        p.Texto(330, 766, $"Liberado em...: {Formato.Data(laudo.Emissao)}");
        p.Texto(330, 754, $"Guia..........: {laudo.Protocolo}");
        p.Linha(Margem, 744, Direita, Destaque);
        return (p, 722m);
    }
}

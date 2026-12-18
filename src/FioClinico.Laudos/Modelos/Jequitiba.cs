namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Sistema importado: ponto no lugar da vírgula e milhar sem separador. A referência traz faixas por idade
/// e o histórico vem numa linha abaixo de cada exame.
/// </summary>
public sealed class Jequitiba : Modelo
{
    private const decimal FimDaPagina = 100m;

    public override string Id => "jequitiba";
    public override string Laboratorio => "Jequitibá Exemplo Centro Diagnóstico";
    protected override Cor Destaque => new(0.14m, 0.36m, 0.24m);

    protected override Escrita EscritaDe(Analito analito)
    {
        var nome = analito.Codigo switch
        {
            "COLESTEROL_HDL" => "Colesterol - HDL",
            "COLESTEROL_LDL" => "Colesterol - LDL",
            "TRIGLICERIDES" => "Triglicerídeos",
            "TSH" => "TSH - Hormônio tireoestimulante",
            _ => analito.Nome,
        };
        return base.EscritaDe(analito) with { Nome = nome };
    }

    protected override string EscreverLimite(string valor) => $"< {valor}";

    protected override string EscreverFaixa(Faixa faixa, int casas) => Ponto(base.EscreverFaixa(faixa, casas));

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var (p, y) = Abrir(laudo, pdf);
        foreach (var medida in laudo.Medidas)
        {
            if (y < FimDaPagina) (p, y) = Abrir(laudo, pdf);

            var i = Imprimir(medida, laudo.Paciente.Sexo);
            i = i with { Valor = Ponto(i.Valor), Referencia = $"Acima de 18 anos: {i.Referencia}" };
            p.Texto(Margem, y, i.Nome, Fonte.Negrito, 10);
            var caixa = p.Texto(250, y, i.Valor, Fonte.Negrito, 10);
            p.Texto(250 + caixa.Largura + 4, y, i.Unidade);
            p.Texto(360, y, i.Referencia, tamanho: 8);

            var antes = laudo.Anteriores
                .SelectMany(l => l.Medidas.Where(m => m.Analito == medida.Analito)
                    .Select(m => $"{Formato.Data(l.Coleta)}: {Ponto(Imprimir(m, laudo.Paciente.Sexo).Valor)}"))
                .ToList();
            if (antes.Count > 0) p.Texto(Margem, y - 11, $"Histórico   {string.Join("   ", antes)}", tamanho: 8, cor: Cor.Cinza);
            p.Linha(Margem, y - 17, Direita, Cor.Cinza);
            itens.Add(Item(medida, i, p, caixa));
            y -= 32;
        }
    }

    private static string Ponto(string texto) => texto.Replace(".", "").Replace(',', '.');

    private (PaginaPdf Pagina, decimal Y) Abrir(Laudo laudo, DocumentoPdf pdf)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 798, Laboratorio, Fonte.Negrito, 14, Destaque);
        p.Texto(Margem, 778, $"Nome: {laudo.Paciente.Nome}   Sexo: {laudo.Paciente.Sexo}   Nasc: {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Margem, 764, $"Coletado: {Formato.Data(laudo.Coleta)} 07:40   Emitido: {Formato.Data(laudo.Emissao)} 18:05   Amostra {laudo.Protocolo}");
        p.Linha(Margem, 754, Direita, Destaque);
        return (p, 732m);
    }
}

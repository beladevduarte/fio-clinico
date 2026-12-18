namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Um bloco por exame, sem tabela. Quando a referência muda com o sexo, o laudo traz as duas faixas
/// e quem lê precisa escolher a certa.
/// </summary>
public sealed class Baoba : Modelo
{
    private const decimal FimDaPagina = 96m;

    public override string Id => "baoba";
    public override string Laboratorio => "Baobá Exemplo Análises Clínicas";
    protected override Cor Destaque => new(0.16m, 0.42m, 0.30m);

    protected override Escrita EscritaDe(Analito analito) => analito.Codigo switch
    {
        "HEMACIAS" => new("Eritrócitos", analito.Unidade, 1m, 2),
        "GLICOSE" => new("Glicemia em jejum", analito.Unidade, 1m, 0),
        "TSH" => new("Hormônio tireoestimulante (TSH)", "mUI/L", 1m, 2),
        _ => base.EscritaDe(analito),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var (p, y) = Abrir(laudo, pdf);
        foreach (var medida in laudo.Medidas)
        {
            if (y < FimDaPagina) (p, y) = Abrir(laudo, pdf);

            var i = Imprimir(medida, laudo.Paciente.Sexo);
            i = i with { Nome = i.Nome.ToUpperInvariant() };
            if (medida.Analito.FaixaDependeDoSexo)
                i = i with { Referencia = $"Mulheres: {FaixaDe(medida.Analito, Sexo.Feminino)} | Homens: {FaixaDe(medida.Analito, Sexo.Masculino)}" };

            p.Texto(Margem, y, i.Nome, Fonte.Negrito, 9.5m, Destaque);
            p.Texto(Margem + 10, y - 13, "Resultado:");
            var caixa = p.Texto(102, y - 13, i.Valor, Fonte.Negrito, 10);
            p.Texto(102 + caixa.Largura + 4, y - 13, i.Unidade);
            p.Texto(270, y - 13, $"Valor de referência: {i.Referencia}", tamanho: 8);
            p.Linha(Margem, y - 22, Direita, new(0.85m, 0.85m, 0.85m));
            itens.Add(Item(medida, i, p, caixa));
            y -= 40;
        }
    }

    private (PaginaPdf Pagina, decimal Y) Abrir(Laudo laudo, DocumentoPdf pdf)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 792, Laboratorio, Fonte.Negrito, 15, Destaque);
        p.Linha(Margem, 782, Direita, Destaque, 2);
        p.Texto(Margem, 764, laudo.Paciente.Nome, Fonte.Negrito, 10);
        p.Texto(Margem, 750, $"{laudo.Paciente.Sexo}, nascimento em {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Direita, 764, $"Pedido {laudo.Protocolo}", aDireita: true);
        p.Texto(Direita, 750, $"Coletado em {Formato.Data(laudo.Coleta)} | Liberado em {Formato.Data(laudo.Emissao)}", aDireita: true);
        return (p, 716m);
    }
}

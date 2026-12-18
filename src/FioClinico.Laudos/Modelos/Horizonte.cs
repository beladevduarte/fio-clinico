namespace FioClinico.Laudos.Modelos;

/// <summary>Dois exames lado a lado, em cartões: nome em cima, resultado no meio e referência embaixo.</summary>
public sealed class Horizonte : Modelo
{
    private const decimal LarguraDoCartao = 246m;

    public override string Id => "horizonte";
    public override string Laboratorio => "Horizonte Exemplo Saúde";
    protected override Cor Destaque => new(0.45m, 0.20m, 0.42m);

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"{Formato.Numero(min, casas)}-{Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"> {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"< {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 796, Laboratorio, Fonte.Negrito, 17, Destaque);
        p.Texto(Direita, 800, $"Pedido {laudo.Protocolo}", tamanho: 8, aDireita: true);
        p.Texto(Margem, 770, laudo.Paciente.Nome, Fonte.Negrito, 11);
        p.Texto(Margem, 756, $"{laudo.Paciente.Sexo}, nascimento {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Direita, 770, $"Coleta {Formato.Data(laudo.Coleta)}", aDireita: true);
        p.Texto(Direita, 756, $"Emissão {Formato.Data(laudo.Emissao)}", aDireita: true);

        var y = 726m;
        foreach (var par in laudo.Medidas.Chunk(2))
        {
            for (var coluna = 0; coluna < par.Length; coluna++)
            {
                var x = Margem + coluna * (LarguraDoCartao + 18);
                var i = Imprimir(par[coluna], laudo.Paciente.Sexo);
                p.Linha(x, y + 13, x + LarguraDoCartao, Destaque);
                p.Texto(x, y, i.Nome, tamanho: 9, cor: Cor.Cinza);
                var caixa = p.Texto(x, y - 19, i.Valor, Fonte.Negrito, 15, Destaque);
                p.Texto(x + caixa.Largura + 4, y - 19, i.Unidade, tamanho: 9);
                p.Texto(x, y - 33, $"Ref.: {i.Referencia}", tamanho: 8);
                itens.Add(Item(par[coluna], i, p, caixa));
            }

            y -= 60;
        }
    }
}

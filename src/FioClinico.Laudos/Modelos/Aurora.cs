namespace FioClinico.Laudos.Modelos;

/// <summary>O caso simples: uma tabela com exame, resultado, unidade e referência em colunas.</summary>
public sealed class Aurora : Modelo
{
    public override string Id => "aurora";
    public override string Laboratorio => "Laboratório Exemplo Aurora";
    protected override Cor Destaque => new(0.72m, 0.36m, 0.12m);

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Retangulo(0, 826, PaginaPdf.LarguraA4, 16, Destaque);
        p.Texto(Margem, 788, Laboratorio, Fonte.Negrito, 17, Destaque);
        p.Texto(Direita, 788, $"Protocolo {laudo.Protocolo}", aDireita: true);

        p.Texto(Margem, 758, $"Paciente: {laudo.Paciente.Nome}");
        p.Texto(340, 758, $"Nascimento: {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(Margem, 743, $"Sexo: {laudo.Paciente.Sexo}");
        p.Texto(340, 743, $"Data da coleta: {Formato.Data(laudo.Coleta)}");
        p.Texto(340, 728, $"Data de emissão: {Formato.Data(laudo.Emissao)}");

        var y = 696m;
        foreach (var grupo in laudo.PorGrupo())
        {
            p.Texto(Margem, y, Catalogo.Titulo(grupo.Key), Fonte.Negrito, 11, Destaque);
            y -= 17;
            p.Texto(Margem, y, "Exame", Fonte.Negrito, 8, Cor.Cinza);
            p.Texto(290, y, "Resultado", Fonte.Negrito, 8, Cor.Cinza, aDireita: true);
            p.Texto(304, y, "Unidade", Fonte.Negrito, 8, Cor.Cinza);
            p.Texto(400, y, "Valores de referência", Fonte.Negrito, 8, Cor.Cinza);
            p.Linha(Margem, y - 5, Direita);
            y -= 18;

            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                p.Texto(Margem, y, i.Nome);
                var caixa = p.Texto(290, y, i.Valor, Fonte.Negrito, aDireita: true);
                p.Texto(304, y, i.Unidade);
                p.Texto(400, y, i.Referencia);
                itens.Add(Item(medida, i, p, caixa));
                y -= 15;
            }

            y -= 16;
        }
    }
}

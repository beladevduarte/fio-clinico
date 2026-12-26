using System.Globalization;

namespace FioClinico.Laudos.Modelos;

/// <summary>Coluna do método entre o nome e o resultado, datas com ponto e faixa entre parênteses colada na unidade.</summary>
public sealed class Paineira : Modelo
{
    public override string Id => "paineira";
    public override string Laboratorio => "Paineira Exemplo Diagnóstica";
    protected override Cor Destaque => new(0.26m, 0.42m, 0.22m);

    protected override Escrita EscritaDe(Analito analito)
    {
        var nome = analito.Codigo switch
        {
            "COLESTEROL_HDL" => "HDL-C",
            "COLESTEROL_LDL" => "LDL-C (calculado)",
            "GLICOSE" => "Glicose, plasma",
            "CREATININA" => "Creatinina, soro",
            _ => analito.Nome,
        };
        return base.EscritaDe(analito) with { Nome = nome };
    }

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 798, Laboratorio, Fonte.Negrito, 15, Destaque);
        p.Texto(Margem, 776, $"Paciente: {laudo.Paciente.Nome}");
        p.Texto(Margem, 763, $"Nascimento: {ComPonto(laudo.Paciente.Nascimento)}   Sexo: {laudo.Paciente.Sexo}");
        p.Texto(Direita, 776, $"Coleta: {ComPonto(laudo.Coleta)}", aDireita: true);
        p.Texto(Direita, 763, $"Emissão: {ComPonto(laudo.Emissao)}", aDireita: true);
        p.Linha(Margem, 752, Direita, Destaque);

        var y = 730m;
        foreach (var grupo in laudo.PorGrupo())
        {
            p.Texto(Margem, y, Catalogo.Titulo(grupo.Key), Fonte.Negrito, 10, Destaque);
            y -= 17;
            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                p.Texto(Margem + 6, y, i.Nome);
                p.Texto(180, y, Metodo(medida.Analito.Grupo), tamanho: 8, cor: Cor.Cinza);
                var caixa = p.Texto(330, y, i.Valor, Fonte.Negrito);
                p.Texto(330 + caixa.Largura + 3, y, i.Unidade);
                p.Texto(455, y, $"({i.Referencia})", tamanho: 8);
                itens.Add(Item(medida, i, p, caixa));
                y -= 15;
            }

            y -= 10;
        }
    }

    private static string Metodo(Grupo grupo) => grupo switch
    {
        Grupo.Hemograma => "Impedância e citometria",
        Grupo.Tireoide => "Quimioluminescência",
        _ => "Enzimático colorimétrico",
    };

    private static string ComPonto(DateOnly data) => data.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}

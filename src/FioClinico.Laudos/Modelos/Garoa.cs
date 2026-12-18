namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Coluna do resultado anterior antes da atual, com a data só no cabeçalho. A unidade não fica ao lado
/// do valor: aparece uma vez, no fim da referência.
/// </summary>
public sealed class Garoa : Modelo
{
    public override string Id => "garoa";
    public override string Laboratorio => "Garoa Exemplo Laboratório Clínico";
    protected override Cor Destaque => new(0.30m, 0.33m, 0.38m);

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 796, Laboratorio, Fonte.Negrito, 15, Destaque);
        p.Texto(Margem, 774, $"Paciente: {laudo.Paciente.Nome}");
        p.Texto(Margem, 760, $"Nascimento: {Formato.Data(laudo.Paciente.Nascimento)}");
        p.Texto(250, 760, $"Sexo: {laudo.Paciente.Sexo}");
        p.Texto(Direita, 774, $"OS {laudo.Protocolo}", aDireita: true);
        p.Texto(Direita, 760, $"Coletado em {Formato.Data(laudo.Coleta)}", aDireita: true);
        p.Texto(Direita, 746, $"Emitido em {Formato.Data(laudo.Emissao)}", aDireita: true);

        var passado = laudo.Anteriores.MaxBy(l => l.Coleta);
        var y = 716m;
        p.Texto(Margem, y, "Exame", Fonte.Negrito, 8);
        p.Texto(260, y, passado is null ? "Anterior" : Formato.Data(passado.Coleta), Fonte.Negrito, 8, aDireita: true);
        p.Texto(340, y, Formato.Data(laudo.Coleta), Fonte.Negrito, 8, aDireita: true);
        p.Texto(370, y, "Referência", Fonte.Negrito, 8);
        p.Linha(Margem, y - 5, Direita, Destaque);
        y -= 20;

        foreach (var medida in laudo.Medidas)
        {
            var i = Imprimir(medida, laudo.Paciente.Sexo);
            i = i with { Referencia = $"{i.Referencia} {i.Unidade}" };
            var antes = passado?.Medidas.FirstOrDefault(m => m.Analito == medida.Analito);
            p.Texto(Margem, y, i.Nome);
            p.Texto(260, y, antes is null ? "-" : Imprimir(antes, laudo.Paciente.Sexo).Valor, aDireita: true);
            var caixa = p.Texto(340, y, i.Valor, aDireita: true);
            p.Texto(370, y, i.Referencia);
            itens.Add(Item(medida, i, p, caixa));
            y -= 16;
        }
    }
}

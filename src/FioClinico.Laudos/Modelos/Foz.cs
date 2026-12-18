namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Cada exame ocupa várias linhas: material e método ficam entre o nome e o resultado, e a referência
/// vem por último, numa linha própria.
/// </summary>
public sealed class Foz : Modelo
{
    private const decimal FimDaPagina = 120m;

    public override string Id => "foz";
    public override string Laboratorio => "Foz Exemplo Diagnósticos";
    protected override Cor Destaque => new(0.10m, 0.40m, 0.48m);

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var (p, y) = Abrir(laudo, pdf);
        foreach (var medida in laudo.Medidas)
        {
            if (y < FimDaPagina) (p, y) = Abrir(laudo, pdf);

            var i = Imprimir(medida, laudo.Paciente.Sexo);
            var publico = medida.Analito.FaixaDependeDoSexo
                ? laudo.Paciente.Sexo == Sexo.Feminino ? "Mulheres adultas" : "Homens adultos"
                : "Adultos";
            i = i with { Referencia = $"{publico}: {i.Referencia} {i.Unidade}" };

            p.Texto(Margem, y, i.Nome, Fonte.Negrito, 10, Destaque);
            p.Texto(Margem, y - 12, $"Material: {(medida.Analito.Grupo == Grupo.Hemograma ? "sangue total com EDTA" : "soro")}", tamanho: 8, cor: Cor.Cinza);
            p.Texto(Margem, y - 22, "Método: automatizado", tamanho: 8, cor: Cor.Cinza);
            p.Texto(Margem, y - 36, "Resultado");
            var caixa = p.Texto(120, y - 36, i.Valor, Fonte.Negrito);
            p.Texto(120 + caixa.Largura + 3, y - 36, i.Unidade);
            p.Texto(Margem, y - 48, "Valores de referência", tamanho: 8);
            p.Texto(Margem, y - 58, i.Referencia, tamanho: 8);
            itens.Add(Item(medida, i, p, caixa));
            y -= 82;
        }
    }

    private (PaginaPdf Pagina, decimal Y) Abrir(Laudo laudo, DocumentoPdf pdf)
    {
        var p = pdf.NovaPagina();
        p.Texto(Margem, 796, Laboratorio, Fonte.Negrito, 16, Destaque);
        p.Texto(Margem, 774, $"Cliente: {laudo.Paciente.Nome}");
        p.Texto(300, 774, $"Sexo: {laudo.Paciente.Sexo}");
        p.Texto(Direita, 774, $"Nasc.: {Formato.Data(laudo.Paciente.Nascimento)}", aDireita: true);
        p.Texto(Margem, 760, $"Coleta: {Formato.Data(laudo.Coleta)}");
        p.Texto(300, 760, $"Liberação: {Formato.Data(laudo.Emissao)}");
        p.Texto(Direita, 760, $"Ficha {laudo.Protocolo}", aDireita: true);
        p.Linha(Margem, 750, Direita, Destaque);
        return (p, 726m);
    }
}

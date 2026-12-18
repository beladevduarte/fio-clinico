namespace FioClinico.Laudos.Modelos;

/// <summary>
/// Aparência de impressora antiga: letra de largura fixa, pontos ligando o nome ao valor, ano com dois
/// dígitos e cada grupo de exames em uma página.
/// </summary>
public sealed class Cais : Modelo
{
    private const decimal Letra = 9m;
    private const decimal Passo = Letra * 0.6m;
    private const int ColunaDoValor = 30;
    private const int ColunaDaReferencia = 60;

    public override string Id => "cais";
    public override string Laboratorio => "CAIS EXEMPLO LABORATÓRIO";
    protected override Cor Destaque => Cor.Preto;

    protected override Escrita EscritaDe(Analito analito) => analito.Codigo switch
    {
        "COLESTEROL_HDL" => new("HDL-Colesterol", analito.Unidade, 1m, 0),
        "COLESTEROL_LDL" => new("LDL-Colesterol", analito.Unidade, 1m, 0),
        "TRIGLICERIDES" => new("Triglicerídeos", analito.Unidade, 1m, 0),
        "VCM" => new("Volume corpuscular médio", analito.Unidade, 1m, 1),
        _ => base.EscritaDe(analito),
    };

    protected override string EscreverLimite(string valor) => $"< {valor}";

    protected override string EscreverFaixa(Faixa faixa, int casas) => faixa switch
    {
        { Minimo: { } min, Maximo: { } max } => $"{Formato.Numero(min, casas)} - {Formato.Numero(max, casas)}",
        { Minimo: { } min } => $"> {Formato.Numero(min, casas)}",
        { Maximo: { } max } => $"< {Formato.Numero(max, casas)}",
        _ => base.EscreverFaixa(faixa, casas),
    };

    protected override void Desenhar(Laudo laudo, DocumentoPdf pdf, List<ItemGabarito> itens)
    {
        var divisoria = new string('=', 94);
        foreach (var grupo in laudo.PorGrupo())
        {
            var p = pdf.NovaPagina();
            Escrever(p, 792, 0, Laboratorio);
            Escrever(p, 778, 0, divisoria);
            Escrever(p, 764, 0, $"PACIENTE: {laudo.Paciente.Nome.ToUpperInvariant()}");
            Escrever(p, 751, 0, $"NASC.: {Formato.Data(laudo.Paciente.Nascimento)}   SEXO: {laudo.Paciente.Sexo.ToString()[0]}   PROTOCOLO: {laudo.Protocolo}");
            Escrever(p, 738, 0, $"COLETA: {Formato.DataCurta(laudo.Coleta)}   EMISSÃO: {Formato.DataCurta(laudo.Emissao)}");
            Escrever(p, 724, 0, divisoria);
            Escrever(p, 698, 0, Catalogo.Titulo(grupo.Key).ToUpperInvariant());
            Escrever(p, 685, 0, "(VALORES DE REFERÊNCIA ENTRE COLCHETES)");

            var y = 662m;
            foreach (var medida in grupo)
            {
                var i = Imprimir(medida, laudo.Paciente.Sexo);
                Escrever(p, y, 0, $"{i.Nome.PadRight(ColunaDoValor - 2, '.')}:");
                var caixa = Escrever(p, y, ColunaDoValor, i.Valor);
                Escrever(p, y, ColunaDoValor + i.Valor.Length + 1, i.Unidade);
                Escrever(p, y, ColunaDaReferencia, $"[{i.Referencia}]");
                itens.Add(Item(medida, i, p, caixa));
                y -= 16;
            }
        }
    }

    private static Caixa Escrever(PaginaPdf pagina, decimal y, int coluna, string texto) =>
        pagina.Texto(Margem + coluna * Passo, y, texto, Fonte.Monoespacada, Letra);
}

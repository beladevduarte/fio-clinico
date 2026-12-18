using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace FioClinico.Laudos.Tests;

/// <summary>
/// Abre cada PDF com uma biblioteca que não tem nada a ver com o gerador. Se o gabarito diz que o valor
/// está numa posição, é lá que o leitor independente precisa encontrar o mesmo texto.
/// </summary>
public class LeituraDoPdfTests
{
    private static readonly IReadOnlyList<Laudo> Todos = [.. Gerador.Rodadas.SelectMany(Gerador.LaudosDe)];

    public static TheoryData<string> Ids() => new(Todos.Select(l => l.Id));

    [Theory]
    [MemberData(nameof(Ids))]
    public void Cada_valor_do_gabarito_esta_na_posicao_indicada(string id)
    {
        var (pdf, gabarito) = Montar(id);
        using var lido = PdfDocument.Open(pdf.Salvar());

        Assert.Equal(gabarito.Paginas, lido.NumberOfPages);
        Assert.NotEmpty(gabarito.Itens);
        foreach (var item in gabarito.Itens)
        {
            var pagina = lido.GetPage(item.Pagina);
            Assert.Equal(SemEspaco(item.ValorImpresso), SemEspaco(TextoEm(pagina, item.Caixa)));

            var texto = SemEspaco(pagina.Text);
            Assert.Contains(SemEspaco(item.NomeImpresso), texto);
            Assert.Contains(SemEspaco(item.Unidade), texto);
            Assert.Contains(SemEspaco(item.ReferenciaImpressa), texto);
        }
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Toda_pagina_avisa_que_o_documento_e_ficticio(string id)
    {
        using var lido = PdfDocument.Open(Montar(id).Pdf.Salvar());
        Assert.All(lido.GetPages(), pagina => Assert.Contains(SemEspaco(Modelo.Aviso), SemEspaco(pagina.Text)));
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Nenhum_texto_encosta_em_outro_nem_sai_da_pagina(string id)
    {
        foreach (var pagina in Montar(id).Pdf.Paginas)
        {
            var textos = pagina.Textos;
            for (var i = 0; i < textos.Count; i++)
            {
                var a = textos[i].Caixa;
                Assert.True(a.X >= 20 && a.X + a.Largura <= PaginaPdf.LarguraA4 - 20 && a.Y >= 15, $"fora da margem: {textos[i].Texto}");
                for (var j = i + 1; j < textos.Count; j++)
                {
                    var b = textos[j].Caixa;
                    var cruza = a.X < b.X + b.Largura && b.X < a.X + a.Largura && a.Y < b.Y + b.Altura && b.Y < a.Y + a.Altura;
                    Assert.False(cruza, $"\"{textos[i].Texto}\" cruza com \"{textos[j].Texto}\"");
                }
            }
        }
    }

    private static (DocumentoPdf Pdf, Gabarito Gabarito) Montar(string id)
    {
        var laudo = Todos.Single(l => l.Id == id);
        return laudo.Modelo.Montar(laudo);
    }

    private static string TextoEm(Page pagina, Caixa caixa)
    {
        const double folga = 0.5;
        var (x, y) = ((double)caixa.X, (double)caixa.Y);
        return string.Concat(pagina.Letters
            .Where(l => l.StartBaseLine.X >= x - folga && l.EndBaseLine.X <= x + (double)caixa.Largura + folga
                        && l.StartBaseLine.Y >= y && l.StartBaseLine.Y <= y + (double)caixa.Altura)
            .OrderBy(l => l.StartBaseLine.X)
            .Select(l => l.Value));
    }

    private static string SemEspaco(string texto) => string.Concat(texto.Where(c => !char.IsWhiteSpace(c)));
}

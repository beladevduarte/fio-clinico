using System.Text;
using System.Text.RegularExpressions;
using FioClinico.Conferencia;
using FioClinico.Laudos;

namespace FioClinico.Leitura.Tests;

/// <summary>O resumo existe para laudo real: se um dado pessoal aparecer nele, o comando perde o sentido.</summary>
public class RelatorioTests
{
    [Fact]
    public void Resumo_nao_mostra_nome_exame_valor_nem_data()
    {
        foreach (var laudo in Gerador.Rodadas.SelectMany(r => r.Laudos()))
        {
            var (pdf, gabarito) = laudo.Modelo.Montar(laudo);
            var resumo = Resumir(pdf.Salvar());

            Assert.Contains($"resultados lidos ........ {gabarito.Itens.Count}", resumo);
            Assert.DoesNotContain(gabarito.Paciente, resumo, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(gabarito.Laboratorio, resumo, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(laudo.Protocolo, resumo);
            Assert.DoesNotMatch(@"\d[.,/]\d", resumo);
            Assert.DoesNotMatch("(?i)feminino|masculino", resumo);
            Assert.All(gabarito.Itens, i => Assert.DoesNotMatch($@"(?i)\b{Regex.Escape(i.NomeImpresso)}\b", resumo));
        }
    }

    [Fact]
    public void Linha_nao_reconhecida_e_contada_sem_mostrar_o_texto()
    {
        var resumo = Resumir(Pdf((50, 700, "Ferritina"), (250, 700, "81 ng/mL"), (400, 700, "20 a 200")));
        Assert.Contains("avisos de não lido ...... 1", resumo);
        Assert.DoesNotContain("Ferritina", resumo);
        Assert.DoesNotContain("81", resumo);
    }

    [Fact]
    public void Arquivo_ruim_ou_escaneado_nao_derruba_os_outros()
    {
        var vazio = new DocumentoPdf("vazio");
        vazio.NovaPagina();
        var resumo = Resumir(Encoding.UTF8.GetBytes("segredo da pessoa"), null, vazio.Salvar(), Pdf((50, 700, "Glicose"), (250, 700, "85 mg/dL")));

        Assert.DoesNotContain("segredo", resumo);
        Assert.Equal(2, Regex.Count(resumo, "não consegui abrir"));
        Assert.Contains("sem texto", resumo);
        Assert.Contains("Total: 4 laudos, 1 com texto, 1 resultados lidos", resumo);
    }

    [Fact]
    public void Detalhe_mostra_o_que_foi_lido_para_comparar_com_o_pdf()
    {
        var saida = new StringWriter();
        Relatorio.Detalhar(Pdf((50, 700, "Glicose"), (250, 700, "85 mg/dL"), (400, 700, "70 a 99")), saida);
        Assert.Contains("Glicose: 85 mg/dL  [70 a 99]", saida.ToString());
    }

    private static string Resumir(params byte[]?[] arquivos)
    {
        var saida = new StringWriter();
        Relatorio.Resumir(arquivos, saida);
        return saida.ToString();
    }

    private static byte[] Pdf(params (int X, int Y, string Texto)[] textos)
    {
        var pdf = new DocumentoPdf("teste");
        var pagina = pdf.NovaPagina();
        foreach (var (x, y, texto) in textos) pagina.Texto(x, y, texto);
        return pdf.Salvar();
    }
}

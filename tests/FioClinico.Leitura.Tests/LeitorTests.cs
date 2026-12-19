using System.Text;
using FioClinico.Laudos;

namespace FioClinico.Leitura.Tests;

/// <summary>Casos pequenos, montados à mão, para cada regra da leitura.</summary>
public class LeitorTests
{
    [Fact]
    public void Le_valor_unidade_referencia_e_posicao()
    {
        var item = Assert.Single(Ler((50, 700, "Hemoglobina"), (250, 700, "13,4 g/dL"), (400, 700, "12,0 a 15,5")).Itens);

        Assert.Equal(("HEMOGLOBINA", "Hemoglobina", "13,4", "=", 13.4m, "g/dL"),
            (item.Codigo, item.Nome, item.ValorImpresso, item.Operador, item.Valor, item.Unidade));
        Assert.Equal((12.0m, 15.5m, "12,0 a 15,5"), (item.ReferenciaMinima, item.ReferenciaMaxima, item.Referencia));
        Assert.Equal(1, item.Pagina);
        Assert.InRange(item.Posicao.X, 249.5, 250.5);
        Assert.Equal(Confianca.Alta, item.Confianca);
    }

    [Theory]
    [InlineData("245.000 /mm³", 245000)]
    [InlineData("245 mil/mm³", 245)]
    [InlineData("245 10³/µL", 245)]
    [InlineData("245000/mm3", 245000)]
    [InlineData("1.245.000 /mm³", 1245000)]
    public void Entende_milhar_e_unidades_de_contagem(string escrito, int esperado)
    {
        var item = Assert.Single(Ler((50, 700, "Plaquetas"), (250, 700, escrito)).Itens);
        Assert.Equal(esperado, item.Valor);
        Assert.NotNull(item.Unidade);
        Assert.DoesNotContain("a unidade não é comum para este exame", item.Duvidas);
    }

    [Theory]
    [InlineData("inferior a 0,01", "<")]
    [InlineData("< 0,01", "<")]
    [InlineData("superior a 0,01", ">")]
    [InlineData("0,01", "=")]
    public void Resultado_fora_do_alcance_do_aparelho_guarda_o_sinal(string escrito, string operador)
    {
        var item = Assert.Single(Ler((50, 700, "TSH"), (200, 700, $"{escrito} µUI/mL"), (400, 700, "0,40 a 4,50")).Itens);
        Assert.Equal((operador, 0.01m, 0.40m), (item.Operador, item.Valor, item.ReferenciaMinima));
    }

    [Theory]
    [InlineData("Hemoglobina glicada")]
    [InlineData("Colesterol HDL/LDL")]
    [InlineData("Creatinina urinária")]
    [InlineData("Colesterol não-HDL")]
    public void Exame_de_nome_parecido_nao_e_confundido(string nome) =>
        Assert.Empty(Ler((50, 700, nome), (250, 700, "5,7 mg/dL")).Itens);

    [Fact]
    public void Resultado_anterior_nao_toma_o_lugar_do_atual()
    {
        var item = Assert.Single(Ler(
            (50, 700, "Glicose"), (150, 700, "98 (15/06/2025)"), (280, 700, "71 mg/dL"), (400, 700, "70 a 99")).Itens);
        Assert.Equal(71, item.Valor);
    }

    [Fact]
    public void Referencia_antes_do_resultado_nao_e_lida_como_resultado()
    {
        var item = Assert.Single(Ler((50, 700, "Glicose"), (150, 700, "70 a 99 mg/dL"), (300, 700, "85 mg/dL")).Itens);
        Assert.Equal(85, item.Valor);
    }

    [Theory]
    [InlineData("Sexo: F", 12.0)]
    [InlineData("Sexo: Masculino", 13.5)]
    public void Faixa_por_sexo_usa_a_do_paciente(string sexo, double minimo)
    {
        var item = Assert.Single(Ler((50, 760, sexo), (50, 700, "HEMOGLOBINA"), (50, 687, "Resultado: 14,0 g/dL"),
            (250, 687, "Valor de referência: Mulheres: 12,0 a 15,5 | Homens: 13,5 a 17,5")).Itens);
        Assert.Equal((decimal)minimo, item.ReferenciaMinima);
    }

    [Fact]
    public void Sem_saber_o_sexo_a_referencia_fica_em_duvida()
    {
        var item = Assert.Single(Ler((50, 700, "HEMOGLOBINA"), (50, 687, "Resultado: 14,0 g/dL"),
            (250, 687, "Referência: Mulheres: 12,0 a 15,5 | Homens: 13,5 a 17,5")).Itens);
        Assert.Null(item.ReferenciaMinima);
        Assert.Equal(Confianca.Baixa, item.Confianca);
    }

    [Fact]
    public void Dois_exames_na_mesma_linha_nao_trocam_de_valor()
    {
        var itens = Ler((50, 700, "Glicose"), (130, 700, "85 mg/dL"), (320, 700, "Creatinina"), (420, 700, "0,90 mg/dL"),
            (50, 688, "Referência: 70 a 99"), (320, 688, "Referência: 0,50 a 1,10")).Itens;
        Assert.Equal([("GLICOSE", 85m, 70m), ("CREATININA", 0.90m, 0.50m)], itens.Select(i => (i.Codigo, i.Valor, i.ReferenciaMinima!.Value)));
    }

    [Fact]
    public void Valor_sem_unidade_vem_com_duvida()
    {
        var item = Assert.Single(Ler((50, 700, "Glicose"), (250, 700, "85"), (400, 700, "70 a 99")).Itens);
        Assert.Equal((85m, null, Confianca.Baixa), (item.Valor, item.Unidade, item.Confianca));
    }

    [Fact]
    public void Exame_repetido_vem_com_duvida() =>
        Assert.All(Ler((50, 700, "Glicose"), (250, 700, "85 mg/dL"), (400, 700, "70 a 99"),
            (50, 600, "Glicose"), (250, 600, "140 mg/dL"), (400, 600, "70 a 99")).Itens, i => Assert.Equal(Confianca.Baixa, i.Confianca));

    [Fact]
    public void Nome_de_exame_sem_resultado_nao_inventa_valor() =>
        Assert.Empty(Ler((50, 700, "Glicose"), (50, 600, "85 mg/dL")).Itens);

    [Theory]
    [InlineData("Data da coleta: 09/10/2025", 2025, 10, 9)]
    [InlineData("COLETA: 09/10/25", 2025, 10, 9)]
    [InlineData("Coleta: 09.10.2025", 2025, 10, 9)]
    [InlineData("Coleta: 09-10-2025", 2025, 10, 9)]
    [InlineData("Material colhido em 1 de março de 2025", 2025, 3, 1)]
    public void Le_a_data_da_coleta(string escrito, int ano, int mes, int dia)
    {
        var lido = Ler((50, 760, "Nascimento: 15/01/1950"), (50, 740, "Emissão: 20/12/2025"), (50, 720, escrito));
        Assert.Equal(new DateOnly(ano, mes, dia), lido.DataColeta);
        Assert.Equal(new DateOnly(2025, 12, 20), lido.DataEmissao);
        Assert.Equal(new DateOnly(1950, 1, 15), lido.Nascimento);
    }

    [Fact]
    public void Data_impossivel_e_ignorada() => Assert.Null(Ler((50, 720, "Coleta: 31/02/2025")).DataColeta);

    [Fact]
    public void Pdf_sem_texto_avisa_em_vez_de_devolver_lista_vazia_calada()
    {
        var pdf = new DocumentoPdf("vazio");
        pdf.NovaPagina();
        Assert.False(Leitor.Ler(pdf.Salvar()).TemTexto);
    }

    [Fact]
    public void Arquivo_que_nao_e_pdf_da_erro_claro() =>
        Assert.Throws<LaudoIlegivelException>(() => Leitor.Ler(Encoding.UTF8.GetBytes("isto não é um PDF")));

    [Fact]
    public void A_leitura_nao_conhece_o_gerador() =>
        Assert.DoesNotContain(typeof(Leitor).Assembly.GetReferencedAssemblies(), a => a.Name!.StartsWith("FioClinico"));

    private static LaudoLido Ler(params (int X, int Y, string Texto)[] textos)
    {
        var pdf = new DocumentoPdf("teste");
        var pagina = pdf.NovaPagina();
        foreach (var (x, y, texto) in textos) pagina.Texto(x, y, texto);
        return Leitor.Ler(pdf.Salvar());
    }
}

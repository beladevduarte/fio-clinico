using FioClinico.Laudos;

namespace FioClinico.Leitura.Tests;

/// <summary>O pior erro é o calado: valor de outro exame, resultado antigo ou exame que some sem aviso.</summary>
public class NaoLidosTests
{
    [Fact]
    public void Exame_sem_resultado_nao_pega_o_valor_do_exame_de_baixo()
    {
        var lido = Ler((50, 700, "Glicose"), (250, 700, "não realizado"), (50, 686, "Ureia"), (250, 686, "30 mg/dL"), (400, 686, "10 a 50"));
        Assert.Empty(lido.Itens);
        Assert.Equal(["GLICOSE", null], lido.NaoLidos.Select(n => n.Codigo));
        Assert.Contains("Ureia", lido.NaoLidos[1].Texto);
    }

    [Fact]
    public void Bloco_sem_resultado_nao_pega_o_resultado_do_bloco_seguinte()
    {
        var lido = Ler((50, 700, "GLICOSE"), (50, 688, "Resultado: não realizado"), (50, 676, "UREIA"), (50, 664, "Resultado: 30 mg/dL"));
        Assert.Empty(lido.Itens);
        Assert.Contains(lido.NaoLidos, n => n.Codigo == "GLICOSE");
    }

    [Fact]
    public void Referencia_do_exame_de_baixo_nao_e_emprestada()
    {
        var lido = Ler((50, 700, "Creatinina"), (250, 700, "0,90 mg/dL"), (50, 686, "Ureia"), (250, 686, "30 mg/dL"), (400, 686, "10 a 50"));
        var item = Assert.Single(lido.Itens);
        Assert.Equal((0.90m, null, Confianca.Baixa), (item.Valor, item.ReferenciaMaxima, item.Confianca));
        Assert.Single(lido.NaoLidos);
    }

    [Theory]
    [InlineData("Hemoglobina glicada", "5,7 %")]
    [InlineData("Ferritina", "80,0 ng/mL")]
    public void Exame_desconhecido_vira_aviso(string nome, string valor)
    {
        var lido = Ler((50, 700, nome), (250, 700, valor), (400, 700, "4,0 a 6,0"));
        Assert.Empty(lido.Itens);
        Assert.Contains(nome, Assert.Single(lido.NaoLidos).Texto);
    }

    [Fact]
    public void Titulo_de_secao_com_nome_de_exame_nao_gera_aviso()
    {
        var lido = Ler((50, 700, "Glicemia de jejum"), (50, 684, "Glicose"), (250, 684, "85 mg/dL"), (400, 684, "70 a 99"));
        Assert.Single(lido.Itens);
        Assert.Empty(lido.NaoLidos);
    }

    [Fact]
    public void Observacao_com_numero_nao_vira_resultado_nem_aviso()
    {
        var lido = Ler((50, 700, "Glicose"), (250, 700, "85 mg/dL"), (400, 700, "70 a 99"),
            (50, 686, "Nota: repetir o exame se o resultado for maior que 126 mg/dL"));
        Assert.Equal(85, Assert.Single(lido.Itens).Valor);
        Assert.Empty(lido.NaoLidos);
    }

    [Theory]
    [InlineData("Anterior", "Atual")]
    [InlineData("10/02/2025", "09/10/2025")]
    public void Coluna_do_resultado_antigo_e_ignorada_pelo_cabecalho(string antiga, string atual)
    {
        var lido = Ler((50, 760, "Coleta: 09/10/2025"), (50, 700, "Exame"), (200, 700, antiga), (300, 700, atual), (400, 700, "Referência"),
            (50, 684, "Glicose (mg/dL)"), (200, 684, "98"), (300, 684, "71"), (400, 684, "70 a 99"));
        var item = Assert.Single(lido.Itens);
        Assert.Equal((71m, "mg/dL", Confianca.Alta), (item.Valor, item.Unidade, item.Confianca));
    }

    [Fact]
    public void Atual_vazio_nao_e_preenchido_com_o_antigo()
    {
        var lido = Ler((50, 700, "Exame"), (200, 700, "Anterior"), (300, 700, "Atual"), (400, 700, "Referência"),
            (50, 684, "Glicose"), (200, 684, "98"), (300, 684, "-"), (400, 684, "70 a 99 mg/dL"));
        Assert.Empty(lido.Itens);
        Assert.Equal("GLICOSE", Assert.Single(lido.NaoLidos).Codigo);
    }

    [Fact]
    public void Dois_numeros_sem_nada_que_os_separe_ficam_em_duvida()
    {
        var item = Assert.Single(Ler((50, 700, "Glicose"), (200, 700, "98"), (300, 700, "71"), (400, 700, "70 a 99 mg/dL")).Itens);
        Assert.Contains("há mais de um número que pode ser o resultado", item.Duvidas);
    }

    [Fact]
    public void Dez_ao_cubo_da_unidade_nao_e_lido_como_valor()
    {
        var item = Assert.Single(Ler((50, 700, "Leucócitos (10³/µL)"), (250, 700, "7,21"), (400, 700, "4,00 a 11,00")).Itens);
        Assert.Equal((7.21m, "10³/µL"), (item.Valor, item.Unidade));
    }

    [Theory]
    [InlineData("Feminino", "H: 13,5 a 17,5 / M: 12,0 a 15,5", 12.0)]
    [InlineData("Masculino", "H: 13,5 a 17,5 / M: 12,0 a 15,5", 13.5)]
    [InlineData("Feminino", "M: 13,5 a 17,5 / F: 12,0 a 15,5", 12.0)]
    [InlineData("Masculino", "M: 13,5 a 17,5 / F: 12,0 a 15,5", 13.5)]
    [InlineData("Masculino", "M: 12,0 a 15,5", null)]
    public void A_letra_M_depende_da_letra_que_vem_com_ela(string sexo, string referencia, double? minimo)
    {
        var item = Assert.Single(Ler((50, 760, $"Sexo: {sexo}"), (50, 700, "Hemoglobina"), (170, 700, referencia), (400, 700, "14,0 g/dL")).Itens);
        Assert.Equal((decimal?)minimo, item.ReferenciaMinima);
        Assert.Equal(minimo is null ? Confianca.Baixa : Confianca.Alta, item.Confianca);
    }

    [Theory]
    [InlineData("Acima de 18 anos: inferior a 190", null, 190)]
    [InlineData("De 18 a 60 anos: 70 a 190", 70, 190)]
    [InlineData("Maiores de 20 anos: até 190", null, 190)]
    public void Idade_nao_e_limite_de_referencia(string referencia, int? minimo, int maximo)
    {
        var item = Assert.Single(Ler((50, 700, "Colesterol total"), (200, 700, "160 mg/dL"), (320, 700, referencia)).Itens);
        Assert.Equal((minimo, maximo, Confianca.Alta), (item.ReferenciaMinima, item.ReferenciaMaxima, item.Confianca));
    }

    [Fact]
    public void Resultado_na_ultima_coluna_nao_usa_a_faixa_do_exame_de_baixo()
    {
        var lido = Ler((50, 700, "VCM"), (170, 700, "80,0 a 100,0"), (300, 700, "fL"), (400, 700, "91,7"),
            (50, 684, "Reticulócitos"), (170, 684, "0,5 a 2,0"), (300, 684, "%"), (400, 684, "1,1"));
        Assert.Equal((80m, Confianca.Alta), (Assert.Single(lido.Itens).ReferenciaMinima!.Value, lido.Itens[0].Confianca));
        Assert.Contains("Reticulócitos", Assert.Single(lido.NaoLidos).Texto);
    }

    [Fact]
    public void Resultado_antigo_com_data_nao_vira_referencia()
    {
        var item = Assert.Single(Ler((50, 700, "TSH"), (150, 700, "3,18 µUI/mL"), (280, 700, "inferior a 0,01 (15/06/2025)")).Itens);
        Assert.Equal((null, Confianca.Baixa), (item.ReferenciaMaxima, item.Confianca));
    }

    [Theory]
    [InlineData("70 a 99", false)]
    [InlineData("de 70 até 99", false)]
    [InlineData("70 a 99 | 100 a 125", true)]
    public void Mais_de_uma_faixa_fica_em_duvida(string referencia, bool duvida)
    {
        var item = Assert.Single(Ler((50, 700, "Glicose"), (200, 700, "85 mg/dL"), (320, 700, referencia)).Itens);
        Assert.Equal(duvida, item.Duvidas.Contains("a referência tem mais de uma faixa"));
    }

    [Theory]
    [InlineData("F", 12.0)]
    [InlineData("M", 13.5)]
    public void Faixas_de_cada_sexo_em_linhas_separadas(string sexo, double minimo)
    {
        var item = Assert.Single(Ler((50, 760, $"Sexo: {sexo}"), (50, 700, "Hemoglobina"), (50, 688, "Resultado: 14,0 g/dL"),
            (50, 676, "Valores de referência"), (50, 664, "Homens: 13,5 a 17,5"), (50, 652, "Mulheres: 12,0 a 15,5")).Itens);
        Assert.Equal(((decimal)minimo, Confianca.Alta), (item.ReferenciaMinima, item.Confianca));
    }

    [Theory]
    [InlineData("Dosagem de creatinina")]
    [InlineData("DETERMINAÇÃO DA CREATININA")]
    public void Nome_depois_de_dosagem_tambem_vale(string titulo)
    {
        var item = Assert.Single(Ler((50, 700, titulo), (50, 688, "Resultado......: 0,90 mg/dL"), (50, 676, "Referência: 0,50 à 1,10")).Itens);
        Assert.Equal((0.90m, 0.50m, Confianca.Alta), (item.Valor, item.ReferenciaMinima!.Value, item.Confianca));
        Assert.Equal("creatinina", item.Nome, ignoreCase: true);
    }

    [Fact]
    public void Bloco_de_exame_desconhecido_vira_aviso_com_o_nome()
    {
        var lido = Ler((50, 700, "UREIA"), (50, 688, "Resultado: 30 mg/dL"), (50, 676, "Referência: 10 a 50"));
        Assert.Empty(lido.Itens);
        Assert.Contains("UREIA", Assert.Single(lido.NaoLidos).Texto);
    }

    [Fact]
    public void Cem_por_cento_dos_leucocitos_nao_e_a_contagem()
    {
        var item = Assert.Single(Ler((50, 700, "Leucócitos"), (180, 700, "100 %"), (260, 700, "6.830"), (350, 700, "4.000 a 11.000"), (480, 700, "(/mm³)")).Itens);
        Assert.Equal((6830m, "/mm³", Confianca.Alta), (item.Valor, item.Unidade, item.Confianca));
    }

    [Theory]
    [InlineData("menor ou igual a 190", null, 190)]
    [InlineData("maior ou igual a 40", 40, null)]
    public void Entende_ou_igual(string referencia, int? minimo, int? maximo)
    {
        var item = Assert.Single(Ler((50, 700, "Colesterol HDL"), (200, 700, "60 mg/dL"), (320, 700, referencia)).Itens);
        Assert.Equal((minimo, maximo), (item.ReferenciaMinima, item.ReferenciaMaxima));
    }

    [Theory]
    [InlineData("70", "99", 70, 99)]
    [InlineData("-", "190", null, 190)]
    [InlineData("40", "-", 40, null)]
    public void Minimo_e_maximo_em_colunas_separadas(string min, string max, int? minimo, int? maximo)
    {
        var item = Assert.Single(Ler((50, 700, "Exame"), (200, 700, "Resultado"), (300, 700, "Unidade"), (400, 700, "Mínimo"), (480, 700, "Máximo"),
            (50, 684, "Glicose"), (200, 684, "85"), (300, 684, "mg/dL"), (400, 684, min), (480, 684, max)).Itens);
        Assert.Equal((85m, minimo, maximo, Confianca.Alta), (item.Valor, item.ReferenciaMinima, item.ReferenciaMaxima, item.Confianca));
    }

    private static LaudoLido Ler(params (int X, int Y, string Texto)[] textos)
    {
        var pdf = new DocumentoPdf("teste");
        var pagina = pdf.NovaPagina();
        foreach (var (x, y, texto) in textos) pagina.Texto(x, y, texto);
        return Leitor.Ler(pdf.Salvar());
    }
}

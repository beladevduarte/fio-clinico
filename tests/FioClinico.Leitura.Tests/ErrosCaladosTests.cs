using FioClinico.Laudos;

namespace FioClinico.Leitura.Tests;

/// <summary>Leituras erradas que saíam como certas. Nenhum dos formatos fictícios mostrava esses casos.</summary>
public class ErrosCaladosTests
{
    [Theory]
    [InlineData("TSH", "0.012 µUI/mL", "0.270 a 4.200", 0.012, 0.270)]
    [InlineData("TSH", "2.345 µUI/mL", "0.270 a 4.200", 2.345, 0.270)]
    [InlineData("Triglicérides", "1.250 mg/dL", "50 a 150", 1250, 50)]
    [InlineData("Leucócitos", "7.250 /mm³", "4.000 a 11.000", 7250, 4000)]
    [InlineData("Leucócitos", "7.250 mil/mm³", "4.000 a 11.000", 7.25, 4)]
    public void Ponto_com_tres_casas_depende_do_exame_e_da_unidade(string nome, string resultado, string referencia, double valor, double minimo)
    {
        var item = Assert.Single(Ler((50, 700, nome), (200, 700, resultado), (400, 700, referencia)).Itens);
        Assert.Equal(((decimal)valor, (decimal)minimo), (item.Valor, item.ReferenciaMinima!.Value));
    }

    [Theory]
    [InlineData("Referência: Masculino: 13,5 a 17,5 | Feminino: 12,0 a 15,5")]
    [InlineData("Referência: Sexo masculino: 13,5 a 17,5")]
    [InlineData("Referência: Masculino 13,5 a 17,5")]
    public void Sexo_da_tabela_de_referencia_nao_e_o_do_paciente(string referencia)
    {
        var lido = Ler((50, 700, "HEMOGLOBINA"), (50, 687, "Resultado: 13,0 g/dL"), (50, 674, referencia));
        Assert.Null(lido.Sexo);
        Assert.Equal(Confianca.Baixa, Assert.Single(lido.Itens).Confianca);
    }

    [Theory]
    [InlineData("Sexo: F", "feminino")]
    [InlineData("Paciente: Pessoa de Exemplo, masculino, 45 anos", "masculino")]
    public void Sexo_do_cabecalho_continua_valendo(string cabecalho, string sexo) =>
        Assert.Equal(sexo, Ler((50, 760, cabecalho), (50, 674, "Masculino: 13,5 a 17,5 | Feminino: 12,0 a 15,5")).Sexo);

    [Theory]
    [InlineData("15/01/50", 1950)]
    [InlineData("15/01/05", 2005)]
    [InlineData("15/01/1950", 1950)]
    public void Ninguem_nasce_depois_da_coleta(string nascimento, int ano) =>
        Assert.Equal(new DateOnly(ano, 1, 15), Ler((50, 760, $"Nascimento: {nascimento}"), (50, 740, "Coleta: 09/10/25")).Nascimento);

    [Fact]
    public void Coleta_vazia_nao_pega_a_data_de_nascimento()
    {
        Assert.Null(Ler((50, 760, "Coleta:"), (50, 740, "Nascimento: 15/01/1950")).DataColeta);
        Assert.Null(Ler((50, 760, "Nascimento"), (200, 760, "Coleta"), (50, 740, "15/01/1950"), (200, 740, "09/10/2025")).DataColeta);
    }

    [Theory]
    [InlineData("Creatinina (urina)")]
    [InlineData("Creatinina - urinária")]
    [InlineData("Hemoglobina (A1c)")]
    [InlineData("Glicose - pós-prandial")]
    [InlineData("Glicose (após 2 horas)")]
    [InlineData("Glicose 120 min")]
    public void Outro_exame_com_o_mesmo_comeco_vira_aviso(string nome)
    {
        var lido = Ler((50, 700, nome), (250, 700, "95 mg/dL"), (400, 700, "20 a 320"));
        Assert.Empty(lido.Itens);
        Assert.Contains(nome, Assert.Single(lido.NaoLidos).Texto);
    }

    [Theory]
    [InlineData("LDL (calculado)")]
    [InlineData("TSH - ultrassensível")]
    [InlineData("Glicose (soro)")]
    public void Detalhe_que_nao_muda_o_exame_nao_atrapalha(string nome) =>
        Assert.Single(Ler((50, 700, nome), (250, 700, "95 mg/dL"), (400, 700, "20 a 320")).Itens);

    [Fact]
    public void Material_urina_abaixo_do_nome_vem_com_duvida()
    {
        var item = Assert.Single(Ler((50, 700, "CREATININA"), (50, 688, "Material: Urina"), (50, 676, "Resultado: 95 mg/dL"), (50, 664, "Referência: 20 a 320")).Itens);
        Assert.Contains("o material parece ser urina, e não sangue", item.Duvidas);
    }

    [Fact]
    public void Limite_da_referencia_nao_vira_resultado_de_exame_nao_realizado()
    {
        var lido = Ler((50, 700, "Colesterol HDL"), (200, 700, "não realizado"), (400, 700, "superior a 40 mg/dL"));
        Assert.Empty(lido.Itens);
        Assert.Equal("COLESTEROL_HDL", Assert.Single(lido.NaoLidos).Codigo);
    }

    [Fact]
    public void Codigo_de_barras_na_linha_nao_derruba_a_leitura()
    {
        var item = Assert.Single(Ler((50, 700, "Glicose"), (120, 700, new string('9', 44)), (480, 700, "85")).Itens);
        Assert.Equal(85, item.Valor);
    }

    [Fact]
    public void Sexo_e_datas_conferem_com_o_gabarito_em_todos_os_formatos()
    {
        foreach (var laudo in Gerador.Rodadas.SelectMany(r => r.Laudos()))
        {
            var (pdf, certo) = laudo.Modelo.Montar(laudo);
            var lido = Leitor.Ler(pdf.Salvar());
            Assert.Equal((laudo.Id, certo.Sexo, certo.Nascimento, certo.DataColeta, certo.DataEmissao),
                (laudo.Id, lido.Sexo, lido.Nascimento, lido.DataColeta, lido.DataEmissao));
        }
    }

    private static LaudoLido Ler(params (int X, int Y, string Texto)[] textos)
    {
        var pdf = new DocumentoPdf("teste");
        var pagina = pdf.NovaPagina();
        foreach (var (x, y, texto) in textos) pagina.Texto(x, y, texto);
        return Leitor.Ler(pdf.Salvar());
    }
}

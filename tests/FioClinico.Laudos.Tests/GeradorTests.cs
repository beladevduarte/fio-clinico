using System.Text;

namespace FioClinico.Laudos.Tests;

public class GeradorTests
{
    private static readonly IReadOnlyList<Laudo> Laudos = Gerador.Laudos();

    [Fact]
    public void Sao_50_laudos_com_os_cinco_formatos_em_partes_iguais()
    {
        Assert.Equal(50, Laudos.Count);
        Assert.Equal(50, Laudos.Select(l => l.Id).Distinct().Count());
        Assert.All(Laudos.GroupBy(l => l.Modelo.Id), formato => Assert.Equal(10, formato.Count()));
        Assert.Equal(5, Laudos.Select(l => l.Modelo.Id).Distinct().Count());
    }

    [Fact]
    public void Gerar_duas_vezes_da_os_mesmos_bytes()
    {
        foreach (var (a, b) in Gerador.Arquivos().Zip(Gerador.Arquivos()))
        {
            Assert.Equal(a.Nome, b.Nome);
            Assert.Equal(a.Conteudo, b.Conteudo);
        }
    }

    [Fact]
    public void Sorteio_segue_a_sequencia_publicada_do_SplitMix64()
    {
        // Primeira saída para a semente 1234567: 6457827717110365317.
        var esperado = (int)(6457827717110365317UL % 1_000_000UL);
        Assert.Equal(esperado, new Sorteio(1234567).Inteiro(0, 999_999));
    }

    [Fact]
    public void Datas_seguem_a_ordem_do_historico()
    {
        foreach (var pessoa in Laudos.GroupBy(l => l.Paciente))
        {
            var coletas = pessoa.Select(l => l.Coleta).ToList();
            Assert.Equal(coletas.Order(), coletas);
            Assert.All(pessoa, l => Assert.True(l.Emissao > l.Coleta && l.Anteriores.All(a => a.Coleta < l.Coleta)));
        }
    }

    [Fact]
    public void Valores_do_mesmo_laudo_sao_coerentes_entre_si()
    {
        foreach (var laudo in Laudos)
        {
            var valor = laudo.Medidas.ToDictionary(m => m.Analito, m => m.Valor);
            var vcm = valor[Catalogo.Hematocrito] * 10 / valor[Catalogo.Hemacias];
            Assert.InRange(valor[Catalogo.Vcm] - vcm, -0.05m, 0.05m);
            if (!valor.TryGetValue(Catalogo.ColesterolTotal, out var total)) continue;
            Assert.Equal(total, valor[Catalogo.Hdl] + valor[Catalogo.Ldl] + valor[Catalogo.Triglicerides] / 5);
        }
    }

    [Fact]
    public void O_conjunto_cobre_os_casos_dificeis()
    {
        var itens = Laudos.SelectMany(l => l.Modelo.Montar(l).Gabarito.Itens).ToList();

        Assert.Contains(itens, i => i.Operador == "<" && i.ValorImpresso.StartsWith("inferior a"));
        Assert.Contains(itens, i => i.Operador == "<" && i.ValorImpresso.StartsWith('<'));
        Assert.Contains(itens, i => i.ValorImpresso.Contains('.') && i.Valor >= 1000);
        Assert.Contains(itens, i => i.Codigo == "LEUCOCITOS" && i.Valor < 20);
        Assert.Contains(itens, i => i.ReferenciaMinima is null);
        Assert.Contains(itens, i => i.ReferenciaMaxima is null);
        Assert.Contains(itens, i => i.Valor < i.ReferenciaMinima);
        Assert.Contains(itens, i => i.Valor > i.ReferenciaMaxima);
        Assert.Contains(Laudos, l => l.Modelo.Id == "duna" && l.Anteriores.Count > 0);
        Assert.Contains(Laudos, l => l.Modelo.Montar(l).Pdf.Paginas.Count > 1);
    }

    [Fact]
    public void Faixa_com_os_dois_sexos_usa_no_gabarito_a_do_paciente()
    {
        foreach (var laudo in Laudos.Where(l => l.Modelo.Id == "baoba"))
        {
            var hemoglobina = laudo.Modelo.Montar(laudo).Gabarito.Itens.Single(i => i.Codigo == "HEMOGLOBINA");
            Assert.Equal("Mulheres: 12,0 a 15,5 | Homens: 13,5 a 17,5", hemoglobina.ReferenciaImpressa);
            Assert.Equal(laudo.Paciente.Sexo == Sexo.Feminino ? 12.0m : 13.5m, hemoglobina.ReferenciaMinima);
        }
    }

    [Fact]
    public void Contagem_em_milhares_converte_valor_e_referencia_juntos()
    {
        foreach (var laudo in Laudos.Where(l => l.Modelo.Id == "estuario"))
        {
            var original = laudo.Medidas.Single(m => m.Analito == Catalogo.Leucocitos).Valor;
            var item = laudo.Modelo.Montar(laudo).Gabarito.Itens.Single(i => i.Codigo == "LEUCOCITOS");
            Assert.Equal(original, item.Valor * 1000);
            Assert.Equal("de 4,00 até 11,00", item.ReferenciaImpressa);
        }
    }

    [Theory]
    [InlineData(1234567.5, 1, "1.234.567,5")]
    [InlineData(245000, 0, "245.000")]
    [InlineData(0.01, 2, "0,01")]
    [InlineData(7.2, 2, "7,20")]
    public void Numeros_saem_no_formato_brasileiro(double valor, int casas, string esperado) =>
        Assert.Equal(esperado, Formato.Numero((decimal)valor, casas));

    [Fact]
    public void Caractere_que_a_fonte_nao_tem_falha_em_vez_de_virar_interrogacao() =>
        Assert.Throws<ArgumentException>(() => new PaginaPdf(1).Texto(50, 50, "10⁶", Fonte.Monoespacada));

    [Fact]
    public void Gabarito_mantem_acentos_legiveis_e_termina_linhas_com_LF()
    {
        var json = Encoding.UTF8.GetString(Gerador.Arquivos().First(a => a.Nome.EndsWith(".json")).Conteudo);
        Assert.Contains("Baobá Exemplo Análises Clínicas", json);
        Assert.DoesNotContain("\\u00", json);
        Assert.DoesNotContain('\r', json);
    }
}

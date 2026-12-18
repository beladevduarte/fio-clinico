using FioClinico.Demonstracao;
using FioClinico.Laudos;

namespace FioClinico.Leitura.Tests;

public class UnidadesTests
{
    [Theory]
    [InlineData("/mm³", 1)]
    [InlineData("mil/mm³", 1000)]
    [InlineData("10³/µL", 1000)]
    [InlineData("g/dL", null)]
    [InlineData(null, null)]
    public void Contagem_vai_para_a_mesma_escala(string? unidade, int? fator) =>
        Assert.Equal((decimal?)fator, Unidades.Fator("PLAQUETAS", unidade));

    [Fact]
    public void Todo_exame_de_todo_formato_tem_conversao()
    {
        foreach (var laudo in Gerador.Rodadas.SelectMany(r => r.Laudos()))
        {
            foreach (var (item, medida) in laudo.Modelo.Montar(laudo).Gabarito.Itens.Zip(laudo.Medidas))
                Assert.Equal(medida.Valor, item.Valor * Unidades.Fator(item.Codigo, item.Unidade)!.Value);
        }
    }
}

using FioClinico.Laudos;
using FioClinico.Medicao;

namespace FioClinico.Leitura.Tests;

/// <summary>Um medidor que sempre diz 100% não serve. Aqui a leitura é estragada de propósito.</summary>
public class MedidorTests
{
    private static readonly Gabarito Certo = Gerador.Laudos()[0].Modelo.Montar(Gerador.Laudos()[0]).Gabarito;

    [Fact]
    public void Leitura_perfeita_acerta_tudo()
    {
        var placar = Medidor.Medir(Certo, Perfeita());
        Assert.Equal((Certo.Itens.Count, Certo.Itens.Count, Certo.Itens.Count, 1, 0, 0),
            (placar.Valor, placar.Unidade, placar.Posicao, placar.Datas, placar.ErrosSemAviso, placar.ErrosComAviso));
    }

    [Fact]
    public void Valor_errado_com_confianca_alta_e_erro_sem_aviso()
    {
        var placar = Medidor.Medir(Certo, Trocar(i => i with { Valor = i.Valor + 1 }));
        Assert.Equal((Certo.Itens.Count - 1, 1, 0), (placar.Valor, placar.ErrosSemAviso, placar.ErrosComAviso));
    }

    [Fact]
    public void Valor_certo_tirado_de_outro_lugar_da_pagina_tambem_e_erro()
    {
        var placar = Medidor.Medir(Certo, Trocar(i => i with { Posicao = i.Posicao with { X = i.Posicao.X + 80 } }));
        Assert.Equal((Certo.Itens.Count, Certo.Itens.Count - 1, 1), (placar.Valor, placar.Posicao, placar.ErrosSemAviso));
    }

    [Fact]
    public void Sinal_trocado_erro_com_duvida_e_contado_a_parte()
    {
        var placar = Medidor.Medir(Certo, Trocar(i => i with { Operador = "<", Confianca = Confianca.Baixa }));
        Assert.Equal((0, 1), (placar.ErrosSemAviso, placar.ErrosComAviso));
    }

    [Fact]
    public void Exame_nao_encontrado_conta_contra_todos_os_campos()
    {
        var lido = Perfeita();
        var placar = Medidor.Medir(Certo, lido with { Itens = [.. lido.Itens.Skip(1)] });
        Assert.Equal((Certo.Itens.Count - 1, Certo.Itens.Count - 1, Certo.Itens.Count), (placar.Achados, placar.Valor, placar.Exames));
    }

    [Fact]
    public void Exame_inventado_e_erro_sem_aviso()
    {
        var lido = Perfeita();
        Assert.Equal(1, Medidor.Medir(Certo, lido with { Itens = [.. lido.Itens, lido.Itens[0]] }).ErrosSemAviso);
    }

    [Fact]
    public void Falta_so_conta_como_avisada_se_o_aviso_for_daquele_exame()
    {
        var lido = Perfeita();
        var falta = lido with { Itens = [.. lido.Itens.Skip(1)] };
        var certo = new NaoLido("x", 1, "x", lido.Itens[0].Codigo);
        var outro = new NaoLido("Outro exame 999 mg/dL", 1, "x", null);

        Assert.Equal((1, 0), Contar(falta));
        Assert.Equal((0, 0), Contar(falta with { NaoLidos = [certo] }));
        Assert.Equal((1, 1), Contar(falta with { NaoLidos = [outro] }));

        static (int, int) Contar(LaudoLido l) => Medidor.Medir(Certo, l) is var p ? (p.FaltasSemAviso, p.AvisosAToa) : default;
    }

    [Fact]
    public void Duvida_sobre_leitura_certa_e_aviso_a_toa() =>
        Assert.Equal(1, Medidor.Medir(Certo, Trocar(i => i with { Confianca = Confianca.Baixa })).AvisosAToa);

    private static LaudoLido Trocar(Func<ItemLido, ItemLido> troca)
    {
        var lido = Perfeita();
        return lido with { Itens = [troca(lido.Itens[0]), .. lido.Itens.Skip(1)] };
    }

    private static LaudoLido Perfeita() => new(true, Certo.DataColeta, Certo.DataEmissao, Certo.Nascimento, Certo.Sexo,
        [.. Certo.Itens.Select(i => new ItemLido(i.Codigo, i.NomeImpresso, i.ValorImpresso, i.Operador, i.Valor, i.Unidade,
            i.ReferenciaImpressa, i.ReferenciaMinima, i.ReferenciaMaxima, i.Pagina,
            new((double)i.Caixa.X, (double)i.Caixa.Y, (double)i.Caixa.Largura, (double)i.Caixa.Altura), Confianca.Alta, []))], []);
}

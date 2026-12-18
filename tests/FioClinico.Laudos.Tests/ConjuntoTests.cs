namespace FioClinico.Laudos.Tests;

public sealed class ConjuntoTests : IDisposable
{
    private readonly string _pasta = Directory.CreateTempSubdirectory("fio-clinico-").FullName;

    public ConjuntoTests() => Conjunto.Gravar(_pasta);

    public void Dispose() => Directory.Delete(_pasta, recursive: true);

    [Fact]
    public void Pasta_recem_gerada_confere() => Assert.Empty(Conjunto.Conferir(_pasta));

    [Fact]
    public void Arquivo_que_nao_saiu_do_gerador_e_barrado()
    {
        Directory.CreateDirectory(Path.Combine(_pasta, "outros"));
        File.WriteAllText(Path.Combine(_pasta, "outros", "exame.pdf"), "x");
        var problema = Assert.Single(Conjunto.Conferir(_pasta));
        Assert.StartsWith("não saiu do gerador", problema);
        Assert.EndsWith("exame.pdf", problema);
    }

    [Fact]
    public void Arquivo_trocado_mantendo_o_nome_e_barrado()
    {
        var alvo = Directory.EnumerateFiles(_pasta, "*.pdf").Order().First();
        File.AppendAllText(alvo, " ");
        Assert.Equal([$"diferente do gerado: {Path.GetFileName(alvo)}"], Conjunto.Conferir(_pasta));
    }

    [Fact]
    public void Arquivo_faltando_e_apontado()
    {
        var alvo = Directory.EnumerateFiles(_pasta, "*.json").Order().First();
        File.Delete(alvo);
        Assert.Equal([$"falta: {Path.GetFileName(alvo)}"], Conjunto.Conferir(_pasta));
    }
}

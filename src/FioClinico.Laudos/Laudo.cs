namespace FioClinico.Laudos;

public sealed record Paciente(string Nome, DateOnly Nascimento, Sexo Sexo);

/// <param name="AbaixoDoLimite">O aparelho não mede abaixo de <paramref name="Valor"/>: o laudo traz "inferior a".</param>
public sealed record Medida(Analito Analito, decimal Valor, bool AbaixoDoLimite = false);

public sealed record Laudo(
    string Id,
    Paciente Paciente,
    Modelo Modelo,
    DateOnly Coleta,
    DateOnly Emissao,
    string Protocolo,
    IReadOnlyList<Medida> Medidas,
    IReadOnlyList<Laudo> Anteriores)
{
    public IEnumerable<IGrouping<Grupo, Medida>> PorGrupo() => Medidas.GroupBy(m => m.Analito.Grupo);
}

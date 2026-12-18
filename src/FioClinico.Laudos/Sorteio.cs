namespace FioClinico.Laudos;

/// <summary>
/// SplitMix64. O System.Random não promete a mesma sequência entre versões do .NET, e aqui a mesma
/// semente precisa gerar os mesmos bytes em qualquer máquina.
/// </summary>
public sealed class Sorteio(ulong semente)
{
    private ulong _estado = semente;

    public int Inteiro(int minimo, int maximoInclusivo)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maximoInclusivo, minimo);
        return minimo + (int)(Proximo() % (ulong)(maximoInclusivo - minimo + 1));
    }

    public decimal Decimal(decimal minimo, decimal maximo, int casas)
    {
        var escala = 1m;
        for (var i = 0; i < casas; i++) escala *= 10m;
        return Inteiro((int)(minimo * escala), (int)(maximo * escala)) / escala;
    }

    public bool Chance(int porCento) => Inteiro(1, 100) <= porCento;

    private ulong Proximo()
    {
        unchecked
        {
            var z = _estado += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }
}

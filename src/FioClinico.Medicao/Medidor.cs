using FioClinico.Laudos;
using FioClinico.Leitura;

namespace FioClinico.Medicao;

/// <summary>Contagem de um formato de laudo. Exame que a leitura não achou conta como erro em todos os campos.</summary>
public sealed record Placar(
    string Formato, int Laudos, int Exames, int Achados, int Valor, int Unidade, int Referencia, int Posicao,
    int Datas, int ErrosSemAviso, int ErrosComAviso)
{
    public static Placar Somar(string nome, IReadOnlyCollection<Placar> placares) => new(
        nome, placares.Sum(p => p.Laudos), placares.Sum(p => p.Exames), placares.Sum(p => p.Achados), placares.Sum(p => p.Valor),
        placares.Sum(p => p.Unidade), placares.Sum(p => p.Referencia), placares.Sum(p => p.Posicao), placares.Sum(p => p.Datas),
        placares.Sum(p => p.ErrosSemAviso), placares.Sum(p => p.ErrosComAviso));
}

public static class Medidor
{
    private const double Tolerancia = 2;

    public static Placar Medir(Gabarito gabarito, LaudoLido lido)
    {
        var restantes = lido.Itens.ToList();
        int achados = 0, valor = 0, unidade = 0, referencia = 0, posicao = 0, semAviso = 0, comAviso = 0;
        foreach (var certo in gabarito.Itens)
        {
            var item = restantes.FirstOrDefault(i => i.Codigo == certo.Codigo);
            if (item is null) continue;
            restantes.Remove(item);
            achados++;

            var valorCerto = item.Valor == certo.Valor && item.Operador == certo.Operador;
            var unidadeCerta = item.Unidade == certo.Unidade;
            var referenciaCerta = item.ReferenciaMinima == certo.ReferenciaMinima && item.ReferenciaMaxima == certo.ReferenciaMaxima;
            var posicaoCerta = item.Pagina == certo.Pagina && Perto(item.Posicao, certo.Caixa);
            if (valorCerto) valor++;
            if (unidadeCerta) unidade++;
            if (referenciaCerta) referencia++;
            if (posicaoCerta) posicao++;
            if (valorCerto && unidadeCerta && referenciaCerta && posicaoCerta) continue;
            if (item.Confianca == Confianca.Alta) semAviso++;
            else comAviso++;
        }

        var datas = lido.DataColeta == gabarito.DataColeta ? 1 : 0;
        // Resultado que não existe no laudo também é erro.
        semAviso += restantes.Count(i => i.Confianca == Confianca.Alta);
        comAviso += restantes.Count(i => i.Confianca == Confianca.Baixa);
        return new("", 1, gabarito.Itens.Count, achados, valor, unidade, referencia, posicao, datas, semAviso, comAviso);
    }

    private static bool Perto(Posicao a, Caixa b) =>
        Math.Abs(a.X - (double)b.X) <= Tolerancia
        && Math.Abs(a.X + a.Largura - (double)(b.X + b.Largura)) <= Tolerancia
        && Math.Abs(a.Y - (double)b.Y) <= Tolerancia;
}

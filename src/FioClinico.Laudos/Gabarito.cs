using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace FioClinico.Laudos;

/// <summary>O que uma leitura perfeita do laudo devolveria.</summary>
public sealed record Gabarito(
    int Versao,
    string Arquivo,
    string Laboratorio,
    string Paciente,
    DateOnly Nascimento,
    string Sexo,
    DateOnly DataColeta,
    DateOnly DataEmissao,
    int Paginas,
    IReadOnlyList<ItemGabarito> Itens)
{
    private static readonly JsonSerializerOptions Opcoes = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public byte[] ParaJson() => Encoding.UTF8.GetBytes(JsonSerializer.Serialize(this, Opcoes) + "\n");
}

/// <param name="Operador">"=" para valor medido, "&lt;" quando o laudo diz "inferior a".</param>
/// <param name="Caixa">Posição do valor na página, para conferir a origem e não só o número.</param>
public sealed record ItemGabarito(
    string Codigo,
    string NomeImpresso,
    string ValorImpresso,
    string Operador,
    decimal Valor,
    string Unidade,
    string ReferenciaImpressa,
    decimal? ReferenciaMinima,
    decimal? ReferenciaMaxima,
    int Pagina,
    Caixa Caixa);

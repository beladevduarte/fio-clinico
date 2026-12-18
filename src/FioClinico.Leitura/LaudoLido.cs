namespace FioClinico.Leitura;

public enum Confianca { Baixa, Alta }

/// <summary>Retângulo em pontos, com origem no canto inferior esquerdo da página.</summary>
public sealed record Posicao(double X, double Y, double Largura, double Altura);

/// <param name="TemTexto">Falso quando o PDF é só imagem. Nesse caso não há o que ler sem OCR.</param>
public sealed record LaudoLido(
    bool TemTexto,
    DateOnly? DataColeta,
    DateOnly? DataEmissao,
    DateOnly? Nascimento,
    string? Sexo,
    IReadOnlyList<ItemLido> Itens,
    IReadOnlyList<NaoLido> NaoLidos);

/// <summary>Algo que parece um resultado e a leitura não conseguiu aproveitar.</summary>
/// <param name="Codigo">Preenchido quando o exame foi reconhecido e só faltou o resultado.</param>
public sealed record NaoLido(string Texto, int Pagina, string Motivo, string? Codigo);

/// <summary>Um resultado sugerido pela leitura. Só vira dado depois que a pessoa confirma.</summary>
/// <param name="Operador">"=", "&lt;" ou "&gt;".</param>
/// <param name="Duvidas">Por que a confiança é baixa, em palavras que a tela de revisão pode mostrar.</param>
public sealed record ItemLido(
    string Codigo,
    string Nome,
    string ValorImpresso,
    string Operador,
    decimal Valor,
    string? Unidade,
    string? Referencia,
    decimal? ReferenciaMinima,
    decimal? ReferenciaMaxima,
    int Pagina,
    Posicao Posicao,
    Confianca Confianca,
    IReadOnlyList<string> Duvidas);

public sealed class LaudoIlegivelException(string mensagem, Exception causa) : Exception(mensagem, causa);

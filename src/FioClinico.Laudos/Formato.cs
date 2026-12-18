using System.Globalization;

namespace FioClinico.Laudos;

/// <summary>Números e datas como aparecem em laudos brasileiros, sem depender do idioma da máquina.</summary>
public static class Formato
{
    private static readonly NumberFormatInfo Brasil = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NumberGroupSizes = [3],
    };

    private static readonly string[] Meses =
    [
        "janeiro", "fevereiro", "março", "abril", "maio", "junho",
        "julho", "agosto", "setembro", "outubro", "novembro", "dezembro",
    ];

    public static string Numero(decimal valor, int casas) => valor.ToString($"N{casas}", Brasil);

    public static string Data(DateOnly data) => data.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string DataCurta(DateOnly data) => data.ToString("dd/MM/yy", CultureInfo.InvariantCulture);

    public static string DataPorExtenso(DateOnly data) => $"{data.Day} de {Meses[data.Month - 1]} de {data.Year}";
}

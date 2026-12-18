namespace FioClinico.Laudos;

public enum Sexo { Feminino, Masculino }

public enum Grupo { Hemograma, Glicemia, Lipidograma, Tireoide, FuncaoRenal }

/// <summary>Limites de referência. Só um dos lados preenchido quer dizer "superior a" ou "inferior a".</summary>
public sealed record Faixa(decimal? Minimo, decimal? Maximo);

public sealed record Analito(
    string Codigo, Grupo Grupo, string Nome, string Unidade, int Casas, Faixa Feminino, Faixa Masculino)
{
    public Faixa FaixaPara(Sexo sexo) => sexo == Sexo.Feminino ? Feminino : Masculino;

    public bool FaixaDependeDoSexo => Feminino != Masculino;
}

/// <summary>
/// Exames que os laudos fictícios podem trazer. As faixas imitam o formato de um laudo comum
/// e servem para testar leitura: não são referência clínica.
/// </summary>
public static class Catalogo
{
    public static readonly Analito Hemacias = new("HEMACIAS", Grupo.Hemograma, "Hemácias", "milhões/mm³", 2, new(3.90m, 5.00m), new(4.30m, 5.70m));
    public static readonly Analito Hemoglobina = new("HEMOGLOBINA", Grupo.Hemograma, "Hemoglobina", "g/dL", 1, new(12.0m, 15.5m), new(13.5m, 17.5m));
    public static readonly Analito Hematocrito = new("HEMATOCRITO", Grupo.Hemograma, "Hematócrito", "%", 1, new(35.0m, 45.0m), new(39.0m, 50.0m));
    public static readonly Analito Vcm = Igual("VCM", Grupo.Hemograma, "VCM", "fL", 1, new(80.0m, 100.0m));
    public static readonly Analito Leucocitos = Igual("LEUCOCITOS", Grupo.Hemograma, "Leucócitos", "/mm³", 0, new(4000m, 11000m));
    public static readonly Analito Plaquetas = Igual("PLAQUETAS", Grupo.Hemograma, "Plaquetas", "/mm³", 0, new(150000m, 450000m));
    public static readonly Analito Glicose = Igual("GLICOSE", Grupo.Glicemia, "Glicose", "mg/dL", 0, new(70m, 99m));
    public static readonly Analito ColesterolTotal = Igual("COLESTEROL_TOTAL", Grupo.Lipidograma, "Colesterol total", "mg/dL", 0, new(null, 190m));
    public static readonly Analito Hdl = Igual("COLESTEROL_HDL", Grupo.Lipidograma, "Colesterol HDL", "mg/dL", 0, new(40m, null));
    public static readonly Analito Ldl = Igual("COLESTEROL_LDL", Grupo.Lipidograma, "Colesterol LDL", "mg/dL", 0, new(null, 130m));
    public static readonly Analito Triglicerides = Igual("TRIGLICERIDES", Grupo.Lipidograma, "Triglicérides", "mg/dL", 0, new(null, 150m));
    public static readonly Analito Tsh = Igual("TSH", Grupo.Tireoide, "TSH", "µUI/mL", 2, new(0.40m, 4.50m));
    public static readonly Analito Creatinina = new("CREATININA", Grupo.FuncaoRenal, "Creatinina", "mg/dL", 2, new(0.50m, 1.10m), new(0.70m, 1.30m));

    public static string Titulo(Grupo grupo) => grupo switch
    {
        Grupo.Hemograma => "Hemograma",
        Grupo.Glicemia => "Glicemia de jejum",
        Grupo.Lipidograma => "Perfil lipídico",
        Grupo.Tireoide => "Função tireoidiana",
        Grupo.FuncaoRenal => "Função renal",
        _ => throw new ArgumentOutOfRangeException(nameof(grupo)),
    };

    private static Analito Igual(string codigo, Grupo grupo, string nome, string unidade, int casas, Faixa faixa) =>
        new(codigo, grupo, nome, unidade, casas, faixa, faixa);
}

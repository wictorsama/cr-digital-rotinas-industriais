namespace CrDigital.Core.Dados;

public class ReuniaoDados
{
    public long Id { get; init; }
    public int PlantaId { get; init; }
    public string Nivel { get; init; } = "N1";
    public string DataReuniao { get; init; } = "";
    public string DiaSemana { get; init; } = "";
    public string Inicio { get; init; } = "";
    public string Fim { get; init; } = "";
    public string Status { get; init; } = "";
    public int CampoTimerSegundos { get; init; }
    public string ResumoTexto { get; init; } = "";
    public string? PlantaNome { get; init; }
    public string? PlantaCodigo { get; init; }
}

public class ReuniaoLinha : ReuniaoDados
{
    public int TotalParticipantes { get; init; }
    public int TotalPresentes { get; init; }
    public int TotalPiaps { get; init; }
    public int TotalPlanosAbertos { get; init; }
}

public class Planta
{
    public int Id { get; init; }
    public string Nome { get; init; } = "";
    public string Codigo { get; init; } = "";
    public bool Ativa { get; init; }
}

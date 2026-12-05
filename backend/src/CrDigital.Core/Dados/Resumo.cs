namespace CrDigital.Core.Dados;

public class ParticipanteLinha
{
    public int PessoaId { get; init; }
    public string? Nome { get; init; }
    public string? Email { get; init; }
    public string? Cargo { get; init; }
    public bool Presente { get; init; }
    public string? Papel { get; init; }
}

public class PilarLinha
{
    public int PilarId { get; init; }
    public string? Descricao { get; init; }
    public int Ordem { get; init; }
    public int TimerSegundos { get; init; }
    public string Observacao { get; init; } = "";
}

public class IndicadorReuniaoLinha
{
    public long Id { get; init; }
    public int IndicadorId { get; init; }
    public string? Nome { get; init; }
    public string? Unidade { get; init; }
    public double IndicadorMeta { get; init; }
    public double LimiteVerde { get; init; }
    public double LimiteAmarelo { get; init; }
    public string Periodo { get; init; } = "";
    public double Real { get; init; }
    public double Acumulado { get; init; }
    public string? OverrideValor { get; init; }
    public string Origem { get; init; } = "SISTEMA";
    public string? MetaValor { get; init; }
}

public class PlanoLinha
{
    public long Id { get; init; }
    public int? DonoId { get; init; }
    public string? DonoNome { get; init; }
    public string? DonoCargo { get; init; }
    public string Descricao { get; init; } = "";
    public string Prazo { get; init; } = "";
    public string Status { get; init; } = "";
    public string Semaforo { get; init; } = "";
    public bool Concluido { get; init; }
}

public record ResumoDados(
    ReuniaoDados Reuniao,
    IReadOnlyList<ParticipanteLinha> Participantes,
    IReadOnlyList<PilarLinha> Pilares,
    IReadOnlyList<IndicadorReuniaoLinha> Indicadores,
    IReadOnlyList<PlanoLinha> Planos,
    IReadOnlyList<ComentarioLinha> ComentariosDosPlanos,
    IReadOnlyList<PiapDados> Piaps,
    IReadOnlyList<EscalonamentoDados> Escalonamentos,
    IReadOnlyList<ComentarioLinha> Comentarios);

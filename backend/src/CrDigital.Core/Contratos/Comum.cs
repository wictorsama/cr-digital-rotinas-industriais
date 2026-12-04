using System.Text.Json.Serialization;

namespace CrDigital.Core.Contratos;

public record Pagina(int Limit, int Offset, bool Descendente);

public record ErroResposta(string Erro)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ValorRecebido { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? ValoresAceitos { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MetodoRecebido { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Caminho { get; init; }
}

public record SaudeResposta(string Status, string Servico, string Banco);

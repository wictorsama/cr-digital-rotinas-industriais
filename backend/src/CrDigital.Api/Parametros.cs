using System.Globalization;
using CrDigital.Core.Contratos;

namespace CrDigital.Api;

public sealed class ParametroInvalidoException(ErroResposta corpo) : Exception(corpo.Erro)
{
    public ErroResposta Corpo { get; } = corpo;
}

/// <summary>Leitura e validação dos parâmetros recebidos na URL.</summary>
public static class Parametros
{
    public const int LimiteMaximo = 100;
    private static readonly string[] NiveisAceitos = ["N1", "N2", "N3", "N4", "N5"];

    public static Pagina LerPagina(string? limit, string? offset, string? ordem, int limitePadrao)
    {
        var limite = limitePadrao;
        if (!string.IsNullOrWhiteSpace(limit) && (!Inteiro(limit, out limite) || limite < 1 || limite > LimiteMaximo))
            throw Invalido("limit inválido");

        var inicio = 0;
        if (!string.IsNullOrWhiteSpace(offset) && !Inteiro(offset, out inicio))
            throw Invalido("offset inválido");

        var descendente = ordem?.Trim().ToLowerInvariant() switch
        {
            null or "" or "asc" => false,
            "desc" => true,
            _ => throw Invalido("ordem inválida")
        };

        return new Pagina(limite, inicio, descendente);
    }

    public static int PlantaId(string texto, string mensagem) =>
        Inteiro(texto, out var id) ? id : throw Invalido(mensagem);

    public static int? PlantaIdOpcional(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;
        return Inteiro(texto, out var id)
            ? id
            : throw new ParametroInvalidoException(new ErroResposta("plantaId inválido") { ValorRecebido = texto });
    }

    public static long ReuniaoId(string texto) =>
        long.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : throw Invalido("ID de reunião inválido");

    public static string? Nivel(string? texto, string mensagem, bool listarAceitos = true)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;
        var nivel = texto.Trim().ToUpperInvariant();
        return NiveisAceitos.Contains(nivel)
            ? nivel
            : throw new ParametroInvalidoException(
                new ErroResposta(mensagem) { ValoresAceitos = listarAceitos ? NiveisAceitos : null });
    }

    public static string? Status(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;
        var status = texto.Trim().ToUpperInvariant();
        return status.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') ? status : throw Invalido("Filtro de status inválido");
    }

    /// <summary>Valores não reconhecidos não filtram.</summary>
    public static bool? Top3(string? texto) => texto?.Trim().ToLowerInvariant() switch
    {
        "true" or "1" or "sim" => true,
        "false" or "0" or "nao" => false,
        _ => null
    };

    // NumberStyles.None aceita apenas dígitos: sinal, ponto e valores fora do tipo são recusados.
    private static bool Inteiro(string texto, out int valor) =>
        int.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out valor);

    private static ParametroInvalidoException Invalido(string mensagem) => new(new ErroResposta(mensagem));
}

using CrDigital.Core.Contratos;
using CrDigital.Core.Repositorios;
using Npgsql;

namespace CrDigital.Api;

public static class Erros
{
    public static (int Status, ErroResposta Corpo) Mapear(Exception falha, PathString caminho) => falha switch
    {
        ParametroInvalidoException invalido => (400, invalido.Corpo),
        ConsultaExcedidaException lenta => (503, new ErroResposta(lenta.Message)),
        // PostgresException significa que o banco respondeu; os demais NpgsqlException são falha de conexão.
        NpgsqlException and not PostgresException => (503, new ErroResposta("Banco indisponível")),
        TimeoutException => (503, new ErroResposta("Banco indisponível")),
        _ => (500, new ErroResposta(MensagemDaRota(caminho.Value ?? "")))
    };

    private static string MensagemDaRota(string caminho)
    {
        if (caminho.StartsWith("/api/reunioes", StringComparison.OrdinalIgnoreCase))
            return caminho.TrimEnd('/').EndsWith("/resumo", StringComparison.OrdinalIgnoreCase)
                ? "Erro ao montar resumo da reunião"
                : "Erro ao listar reuniões";
        if (caminho.StartsWith("/api/dashboard", StringComparison.OrdinalIgnoreCase)) return "Erro ao carregar dashboard da planta";
        if (caminho.StartsWith("/api/piaps", StringComparison.OrdinalIgnoreCase)) return "Erro ao consultar PIAPS";
        if (caminho.StartsWith("/api/escalonamentos", StringComparison.OrdinalIgnoreCase)) return "Erro ao consultar escalonamentos";
        return "Erro interno";
    }

    /// <summary>Recusa métodos diferentes de GET e converte exceções em respostas JSON.</summary>
    public static IApplicationBuilder UseTratamentoDeErros(this IApplicationBuilder app) => app.Use(async (contexto, proximo) =>
    {
        contexto.Response.Headers["x-content-type-options"] = "nosniff";

        if (!HttpMethods.IsGet(contexto.Request.Method))
        {
            contexto.Response.StatusCode = 405;
            await contexto.Response.WriteAsJsonAsync(
                new ErroResposta("Método não permitido") { MetodoRecebido = contexto.Request.Method });
            return;
        }

        try
        {
            await proximo(contexto);
        }
        catch (OperationCanceledException) when (contexto.RequestAborted.IsCancellationRequested)
        {
            // O cliente desistiu da requisição; não há a quem responder.
        }
        catch (Exception falha) when (!contexto.Response.HasStarted)
        {
            var (status, corpo) = Mapear(falha, contexto.Request.Path);
            if (status >= 500)
                contexto.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("Erros")
                    .LogError(falha, "Falha em {Caminho}", contexto.Request.Path);
            contexto.Response.StatusCode = status;
            await contexto.Response.WriteAsJsonAsync(corpo);
        }
    });
}

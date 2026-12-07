using CrDigital.Core.Contratos;
using Microsoft.OpenApi;

namespace CrDigital.Api;

/// <summary>Documento OpenAPI em <c>/openapi/v1.json</c> e tela do Swagger em <c>/swagger</c>.</summary>
public static class Documentacao
{
    private static readonly Dictionary<string, string> Parametros = new()
    {
        ["plantaId"] = "Identificador numérico da planta.",
        ["nivel"] = "Nível da reunião: N1 a N5.",
        ["turno"] = "A ou MANHA, B ou TARDE, C ou NOITE. Outros valores não filtram.",
        ["limit"] = $"Quantidade de itens, de 1 a {Api.Parametros.LimiteMaximo}.",
        ["offset"] = "Quantidade de itens a pular.",
        ["ordem"] = "asc (padrão) ou desc, pelo identificador.",
        ["dias"] = "Quantidade de snapshots, de 1 a 30 (padrão 10). Fora disso, é ignorado.",
        ["status"] = "Status do PIAP, por exemplo ABERTO ou CONCLUIDO.",
        ["top3"] = "true, 1 ou sim; false, 0 ou nao. Outros valores não filtram.",
        ["nivelOrigem"] = "Nível de origem: N1 a N5.",
        ["nivelDestino"] = "Nível de destino: N1 a N5.",
        ["id"] = "Identificador numérico da reunião."
    };

    public static IServiceCollection AddDocumentacao(this IServiceCollection servicos) =>
        servicos.AddOpenApi(opcoes =>
        {
            opcoes.AddDocumentTransformer((documento, _, _) =>
            {
                documento.Info.Title = "CR Digital — API de consulta";
                documento.Info.Description = "Reuniões, indicadores, PIAPS e escalonamentos das rotinas industriais.";
                return Task.CompletedTask;
            });
            opcoes.AddOperationTransformer((operacao, _, _) =>
            {
                foreach (var parametro in operacao.Parameters?.OfType<OpenApiParameter>() ?? [])
                    if (Parametros.TryGetValue(parametro.Name ?? "", out var descricao))
                        parametro.Description = descricao;
                return Task.CompletedTask;
            });
        });

    public static void MapDocumentacao(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "CR Digital v1"));
    }

    /// <summary>Resumo e formatos de resposta de uma rota. 400 e 404 só quando a rota os produz.</summary>
    public static RouteHandlerBuilder Descrever<TResposta>(this RouteHandlerBuilder rota, string resumo, params int[] erros)
    {
        rota.WithSummary(resumo).Produces<TResposta>();
        foreach (var status in erros) rota.Produces<ErroResposta>(status);
        return rota.Produces<ErroResposta>(500).Produces<ErroResposta>(503);
    }
}

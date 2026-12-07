using System.Text.Json;
using CrDigital.Api;
using CrDigital.Api.Endpoints;
using CrDigital.Core.Contratos;
using CrDigital.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var porta = builder.Configuration["PORT"];
builder.WebHost.UseUrls($"http://localhost:{(string.IsNullOrWhiteSpace(porta) ? "3300" : porta.Trim())}");

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);
builder.Services.AddInfraestrutura(builder.Configuration);
builder.Services.AddDocumentacao();

var app = builder.Build();

app.UseTratamentoDeErros();
// Antes do roteamento, para a rota genérica de 404 não capturar os arquivos do Swagger.
app.MapDocumentacao();
app.UseRouting();
app.MapSaude();
app.MapReunioes();
app.MapDashboard();
app.MapPiaps();
app.MapEscalonamentos();
app.MapFallback("{**caminho}", (HttpContext contexto) =>
    Results.Json(new ErroResposta("Rota não encontrada") { Caminho = contexto.Request.Path }, statusCode: 404))
    .ExcludeFromDescription();

app.Run();

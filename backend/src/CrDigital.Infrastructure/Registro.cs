using CrDigital.Core.Repositorios;
using CrDigital.Infrastructure.Repositorios;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrDigital.Infrastructure;

public static class Registro
{
    public static IServiceCollection AddInfraestrutura(this IServiceCollection servicos, IConfiguration config)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        servicos.AddNpgsqlDataSource(ConexaoConfig.MontarConnectionString(config));
        servicos.AddScoped<ExecutorSql>();
        servicos.AddScoped<ISaudeRepositorio, SaudeRepositorio>();
        servicos.AddScoped<IReunioesRepositorio, ReunioesRepositorio>();
        servicos.AddScoped<IPlantasRepositorio, PlantasRepositorio>();
        servicos.AddScoped<IDashboardRepositorio, DashboardRepositorio>();
        servicos.AddScoped<IPiapsRepositorio, PiapsRepositorio>();
        servicos.AddScoped<IEscalonamentosRepositorio, EscalonamentosRepositorio>();
        return servicos;
    }
}

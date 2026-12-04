using Microsoft.Extensions.Configuration;
using Npgsql;

namespace CrDigital.Infrastructure;

public static class ConexaoConfig
{
    public static string MontarConnectionString(IConfiguration config)
    {
        string Ler(string chave, string padrao) =>
            string.IsNullOrWhiteSpace(config[chave]) ? padrao : config[chave]!.Trim();

        return new NpgsqlConnectionStringBuilder
        {
            Host = Ler("PGR_DB_HOST", "localhost"),
            Port = int.Parse(Ler("PGR_DB_PORT", "55432")),
            Database = Ler("PGR_DB_NAME", "pgr_teste"),
            Username = Ler("PGR_DB_USER", "pgr_dev"),
            Password = Ler("PGR_DB_PASSWORD", "pgr_dev_password"),
            Timeout = 5,
            CommandTimeout = 30
        }.ConnectionString;
    }
}

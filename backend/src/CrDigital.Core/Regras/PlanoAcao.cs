namespace CrDigital.Core.Regras;

public static class PlanoAcao
{
    public static bool EstaAberto(bool concluido, string? status) =>
        !concluido && status?.ToUpperInvariant() is not ("CONCLUIDO" or "CANCELADO");
}

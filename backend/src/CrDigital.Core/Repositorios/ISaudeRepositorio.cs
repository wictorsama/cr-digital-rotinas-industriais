namespace CrDigital.Core.Repositorios;

public interface ISaudeRepositorio
{
    Task VerificarAsync(CancellationToken ct);
}

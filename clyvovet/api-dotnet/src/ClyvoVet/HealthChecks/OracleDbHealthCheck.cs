using ClyvoVet.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ClyvoVet.HealthChecks;

public class OracleDbHealthCheck(AppDbContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext healthCheckContext,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var podeConectar = await context.Database.CanConnectAsync(cancellationToken);
            return podeConectar
                ? HealthCheckResult.Healthy("Conexão com o Oracle Database está saudável.")
                : HealthCheckResult.Unhealthy("Não foi possível conectar ao Oracle Database.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Falha ao conectar ao Oracle Database.", ex);
        }
    }
}

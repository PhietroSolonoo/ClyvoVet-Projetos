using ClyvoVet.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ClyvoVet.IntegrationTests.Fixtures;

/// <summary>Sobe a API real via WebApplicationFactory, trocando o Oracle por um banco EF Core InMemory para os testes.</summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove toda configuração prévia do AppDbContext (incluindo o UseOracle registrado
            // como IDbContextOptionsConfiguration<AppDbContext> pelo EF Core 9), não só o
            // DbContextOptions<AppDbContext> em si — senão as duas configurações (Oracle + InMemory)
            // ficam empilhadas e o EF acusa "dois provedores registrados".
            var descritoresParaRemover = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                    || d.ServiceType == typeof(AppDbContext)
                    || d.ServiceType.IsGenericType
                        && d.ServiceType.GetGenericTypeDefinition().Name.StartsWith("IDbContextOptionsConfiguration")
                        && d.ServiceType.GenericTypeArguments.Contains(typeof(AppDbContext)))
                .ToList();
            foreach (var descritor in descritoresParaRemover) services.Remove(descritor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("ClyvoVetIntegrationTests"));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();

        return host;
    }
}

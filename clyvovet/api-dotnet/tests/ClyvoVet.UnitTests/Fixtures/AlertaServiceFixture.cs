using ClyvoVet.Data;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.UnitTests.Fixtures;

/// <summary>Fábrica de AppDbContext isolados (InMemory) compartilhada entre os testes de AlertaService.</summary>
public class AlertaServiceFixture
{
    public AppDbContext CreateContext()
    {
        var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        // Materializa os dados de HasData (tutores/pets/clínicas seed) no banco InMemory.
        context.Database.EnsureCreated();
        return context;
    }
}

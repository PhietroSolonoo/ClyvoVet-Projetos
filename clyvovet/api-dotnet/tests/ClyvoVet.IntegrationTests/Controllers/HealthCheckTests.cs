using System.Net;
using ClyvoVet.IntegrationTests.Fixtures;

namespace ClyvoVet.IntegrationTests.Controllers;

[Collection("Integration Tests")]
public class HealthCheckTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetHealthLive_ApiNoAr_RetornaOkComStatusHealthy()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/health/live");
        var conteudo = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Healthy", conteudo);
    }

    [Fact]
    public async Task GetHealth_BancoDeDadosConectado_RetornaOkComCheckDoBanco()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/health");
        var conteudo = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("oracle-database", conteudo);
    }
}

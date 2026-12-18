using System.Net;
using System.Net.Http.Json;
using ClyvoVet.DTOs;
using ClyvoVet.IntegrationTests.Fixtures;

namespace ClyvoVet.IntegrationTests.Controllers;

[Collection("Integration Tests")]
public class PetsControllerTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetAll_BaseComPetsSeed_RetornaOkComPetSemente()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/pets");

        // Assert
        response.EnsureSuccessStatusCode();
        var pets = await response.Content.ReadFromJsonAsync<List<PetResponseDto>>();
        Assert.NotNull(pets);
        Assert.Contains(pets, p => p.Nome == "Rex");
    }

    [Fact]
    public async Task GetById_IdInexistente_RetornaNotFound()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/pets/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_PetComTutorValido_RetornaCreatedComScoreDeRisco()
    {
        // Arrange
        var dto = new PetCreateDto
        {
            Nome = "Bidu",
            Especie = "Cão",
            Raca = "Poodle",
            DataNascimento = DateTime.Today.AddYears(-3),
            Peso = 8.5m,
            TutorId = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/pets", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var criado = await response.Content.ReadFromJsonAsync<PetResponseDto>();
        Assert.NotNull(criado);
        Assert.Equal("Bidu", criado.Nome);
        Assert.Equal(1, criado.TutorId);
    }

    [Fact]
    public async Task Create_PetComTutorInexistente_RetornaBadRequest()
    {
        // Arrange
        var dto = new PetCreateDto
        {
            Nome = "SemTutor",
            Especie = "Gato",
            Raca = "SRD",
            DataNascimento = DateTime.Today.AddYears(-1),
            Peso = 3m,
            TutorId = 999999
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/pets", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_IdInexistente_RetornaNotFound()
    {
        // Arrange & Act
        var response = await _client.DeleteAsync("/api/pets/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetScoreRisco_PetExistenteDoSeed_RetornaOkComNivelDeRisco()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/pets/1/score-risco");

        // Assert
        response.EnsureSuccessStatusCode();
        var conteudo = await response.Content.ReadAsStringAsync();
        Assert.Contains("nivelRisco", conteudo, StringComparison.OrdinalIgnoreCase);
    }
}

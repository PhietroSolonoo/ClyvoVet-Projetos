using System.Net;
using System.Net.Http.Json;
using ClyvoVet.DTOs;
using ClyvoVet.IntegrationTests.Fixtures;

namespace ClyvoVet.IntegrationTests.Controllers;

[Collection("Integration Tests")]
public class TutoresControllerTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetAll_BaseComTutoresSeed_RetornaOkComTutorSemente()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/tutores");

        // Assert
        response.EnsureSuccessStatusCode();
        var tutores = await response.Content.ReadFromJsonAsync<List<TutorResponseDto>>();
        Assert.NotNull(tutores);
        Assert.Contains(tutores, t => t.Email == "maria@email.com");
    }

    [Fact]
    public async Task GetById_IdInexistente_RetornaNotFound()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/tutores/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_IdExistenteDoSeed_RetornaOkComDadosDoTutor()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/tutores/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var tutor = await response.Content.ReadFromJsonAsync<TutorResponseDto>();
        Assert.NotNull(tutor);
        Assert.Equal("Maria Silva", tutor.Nome);
    }

    [Fact]
    public async Task Create_TutorComEmailUnico_RetornaCreatedComLocationHeader()
    {
        // Arrange
        var dto = new TutorCreateDto
        {
            Nome = "Carlos Pereira",
            Email = $"carlos.{Guid.NewGuid():N}@email.com",
            Telefone = "11988887777"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tutores", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var criado = await response.Content.ReadFromJsonAsync<TutorResponseDto>();
        Assert.NotNull(criado);
        Assert.Equal(dto.Email, criado.Email);
    }

    [Fact]
    public async Task Create_EmailJaCadastradoNoSeed_RetornaBadRequest()
    {
        // Arrange
        var dto = new TutorCreateDto
        {
            Nome = "Outro Nome",
            Email = "maria@email.com",
            Telefone = "11900000000"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tutores", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_SemNomeInformado_RetornaBadRequest()
    {
        // Arrange
        var dto = new TutorCreateDto
        {
            Nome = "",
            Email = $"sememail.{Guid.NewGuid():N}@email.com",
            Telefone = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tutores", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateEDelete_TutorCriadoNoTeste_RetornaNoContentNasDuasOperacoes()
    {
        // Arrange
        var dto = new TutorCreateDto
        {
            Nome = "Tutor Temporário",
            Email = $"temp.{Guid.NewGuid():N}@email.com",
            Telefone = "11911112222"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/tutores", dto);
        var criado = await createResponse.Content.ReadFromJsonAsync<TutorResponseDto>();

        var atualizacao = new TutorCreateDto
        {
            Nome = "Tutor Atualizado",
            Email = dto.Email,
            Telefone = "11933334444"
        };

        // Act
        var updateResponse = await _client.PutAsJsonAsync($"/api/tutores/{criado!.Id}", atualizacao);
        var deleteResponse = await _client.DeleteAsync($"/api/tutores/{criado.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}

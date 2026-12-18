using ClyvoVet.Models;
using ClyvoVet.Services;
using ClyvoVet.UnitTests.Fixtures;

namespace ClyvoVet.UnitTests.Domain;

public class RiscoServiceTests(PetTestDataFixture fixture) : IClassFixture<PetTestDataFixture>
{
    [Fact]
    public void CalcularRisco_PetSaudavelComConsultaRecente_RetornaScoreZeroENivelBaixo()
    {
        // Arrange
        var pet = fixture.CriarPetBase(idadeAnos: 2, peso: 10m);
        pet.Consultas.Add(new Consulta
        {
            Status = StatusConsulta.Realizada,
            DataConsulta = DateTime.Today.AddDays(-10)
        });

        // Act
        var (score, nivel) = RiscoService.CalcularRisco(pet);

        // Assert
        Assert.Equal(0, score);
        Assert.Equal("Baixo", nivel);
    }

    [Fact]
    public void CalcularRisco_PetSemHistoricoDeConsultas_RetornaScoreModeradoPorAusenciaDeConsulta()
    {
        // Arrange
        var pet = fixture.CriarPetBase(idadeAnos: 1, peso: 5m);

        // Act
        var (score, nivel) = RiscoService.CalcularRisco(pet);

        // Assert
        Assert.Equal(30, score);
        Assert.Equal("Moderado", nivel);
    }

    [Fact]
    public void CalcularRisco_PetIdosoComMultiplosFatoresDeRisco_RetornaScoreClampeadoEmCemENivelCritico()
    {
        // Arrange
        var pet = fixture.CriarPetBase(especie: "Cão", peso: 40m, idadeAnos: 12);
        pet.Vacinas.Add(new Vacina { Nome = "V10", ProximaDose = DateTime.Today.AddDays(-5) });
        pet.Vacinas.Add(new Vacina { Nome = "Antirrábica", ProximaDose = DateTime.Today.AddDays(-2) });
        pet.Consultas.Add(new Consulta
        {
            Status = StatusConsulta.Realizada,
            DataConsulta = DateTime.Today.AddDays(-400)
        });
        pet.Medicamentos.Add(new Medicamento { Nome = "A", DataFim = DateTime.Today.AddDays(10) });
        pet.Medicamentos.Add(new Medicamento { Nome = "B", DataFim = DateTime.Today.AddDays(20) });
        pet.Medicamentos.Add(new Medicamento { Nome = "C", DataFim = DateTime.Today.AddDays(30) });

        // Act
        var (score, nivel) = RiscoService.CalcularRisco(pet);

        // Assert
        Assert.Equal(100, score);
        Assert.Equal("Crítico", nivel);
    }

    [Fact]
    public void CalcularRisco_PetComUmMedicamentoAtivoEConsultaHaCemDias_RetornaScoreModerado()
    {
        // Arrange
        var pet = fixture.CriarPetBase(idadeAnos: 6, peso: 10m);
        pet.Consultas.Add(new Consulta
        {
            Status = StatusConsulta.Realizada,
            DataConsulta = DateTime.Today.AddDays(-100)
        });
        pet.Medicamentos.Add(new Medicamento { Nome = "Anti-inflamatório", DataFim = DateTime.Today.AddDays(5) });

        // Act
        var (score, nivel) = RiscoService.CalcularRisco(pet);

        // Assert
        Assert.Equal(23, score);
        Assert.Equal("Moderado", nivel);
    }

    [Fact]
    public void CalcularRisco_GatoAcimaDoPesoIdeal_AdicionaBonusDeDezPontosNoScore()
    {
        // Arrange
        var pet = fixture.CriarPetBase(especie: "Gato", peso: 7m, idadeAnos: 1);
        pet.Consultas.Add(new Consulta
        {
            Status = StatusConsulta.Realizada,
            DataConsulta = DateTime.Today.AddDays(-1)
        });

        // Act
        var (score, nivel) = RiscoService.CalcularRisco(pet);

        // Assert
        Assert.Equal(10, score);
        Assert.Equal("Baixo", nivel);
    }

    [Fact]
    public void CalcularRisco_CaoDentroDoPesoIdeal_NaoAdicionaBonusDeRisco()
    {
        // Arrange
        var pet = fixture.CriarPetBase(especie: "Cão", peso: 20m, idadeAnos: 1);
        pet.Consultas.Add(new Consulta
        {
            Status = StatusConsulta.Realizada,
            DataConsulta = DateTime.Today.AddDays(-1)
        });

        // Act
        var (score, nivel) = RiscoService.CalcularRisco(pet);

        // Assert
        Assert.Equal(0, score);
        Assert.Equal("Baixo", nivel);
    }
}

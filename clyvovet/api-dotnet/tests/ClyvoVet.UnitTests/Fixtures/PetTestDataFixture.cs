using ClyvoVet.Models;

namespace ClyvoVet.UnitTests.Fixtures;

/// <summary>Fábrica de Pets prontos para os cenários de cálculo de risco e alertas, compartilhada entre os testes da classe.</summary>
public class PetTestDataFixture
{
    public Pet CriarPetBase(string especie = "Cão", decimal peso = 10m, int idadeAnos = 2) => new()
    {
        Id = 1,
        Nome = "Rex",
        Especie = especie,
        Raca = "Vira-lata",
        Peso = peso,
        DataNascimento = DateTime.Today.AddYears(-idadeAnos),
        Vacinas = [],
        Consultas = [],
        Medicamentos = []
    };
}

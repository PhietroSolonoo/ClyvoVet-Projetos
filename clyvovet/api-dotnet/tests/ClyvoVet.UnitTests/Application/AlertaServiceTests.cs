using ClyvoVet.Models;
using ClyvoVet.Services;
using ClyvoVet.UnitTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ClyvoVet.UnitTests.Application;

public class AlertaServiceTests(AlertaServiceFixture fixture) : IClassFixture<AlertaServiceFixture>
{
    private const int PetSeedId = 1;

    private static Mock<IClock> CriarClockFixo(DateTime hoje)
    {
        var clock = new Mock<IClock>();
        clock.Setup(c => c.Today).Returns(hoje);
        return clock;
    }

    [Fact]
    public async Task GerarAlertasParaPetAsync_VacinaProximaDeVencerEmDezDias_CriaAlertaDeVacinaProxima()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var hoje = new DateTime(2026, 6, 1);
        context.Vacinas.Add(new Vacina
        {
            PetId = PetSeedId,
            Nome = "Antirrábica",
            DataAplicacao = hoje.AddYears(-1),
            ProximaDose = hoje.AddDays(10)
        });
        await context.SaveChangesAsync();

        var clock = CriarClockFixo(hoje);
        var service = new AlertaService(context, clock.Object);

        // Act
        await service.GerarAlertasParaPetAsync(PetSeedId);

        // Assert
        var alertas = await context.Alertas.Where(a => a.PetId == PetSeedId).ToListAsync();
        Assert.Contains(alertas, a => a.Tipo == TipoAlerta.VacinaProxima && a.Mensagem.Contains("Antirrábica"));
    }

    [Fact]
    public async Task GerarAlertasParaPetAsync_AlertaDeVacinaJaGeradoHoje_NaoDuplicaAlerta()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var hoje = new DateTime(2026, 6, 1);
        context.Vacinas.Add(new Vacina
        {
            PetId = PetSeedId,
            Nome = "V10",
            DataAplicacao = hoje.AddYears(-1),
            ProximaDose = hoje.AddDays(5)
        });
        context.Alertas.Add(new Alerta
        {
            PetId = PetSeedId,
            Tipo = TipoAlerta.VacinaProxima,
            Mensagem = "Vacina 'V10' deve ser aplicada em 5 dia(s). Próxima dose: 06/06/2026.",
            DataAlerta = hoje
        });
        await context.SaveChangesAsync();

        var clock = CriarClockFixo(hoje);
        var service = new AlertaService(context, clock.Object);

        // Act
        await service.GerarAlertasParaPetAsync(PetSeedId);

        // Assert
        var totalAlertasVacina = await context.Alertas
            .CountAsync(a => a.PetId == PetSeedId && a.Tipo == TipoAlerta.VacinaProxima);
        Assert.Equal(1, totalAlertasVacina);
    }

    [Fact]
    public async Task GerarAlertasParaPetAsync_MedicamentoTerminandoEmSeteDias_CriaAlertaDeMedicamentoVencendo()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var hoje = new DateTime(2026, 6, 1);
        context.Medicamentos.Add(new Medicamento
        {
            PetId = PetSeedId,
            Nome = "Anti-inflamatório",
            Dosagem = "10mg",
            DataInicio = hoje.AddDays(-20),
            DataFim = hoje.AddDays(6)
        });
        await context.SaveChangesAsync();

        var clock = CriarClockFixo(hoje);
        var service = new AlertaService(context, clock.Object);

        // Act
        await service.GerarAlertasParaPetAsync(PetSeedId);

        // Assert
        var alertas = await context.Alertas.Where(a => a.PetId == PetSeedId).ToListAsync();
        Assert.Contains(alertas, a => a.Tipo == TipoAlerta.MedicamentoVencendo && a.Mensagem.Contains("Anti-inflamatório"));
    }

    [Fact]
    public async Task GerarAlertasParaPetAsync_SemConsultaHaMaisDeCentoOitentaDias_CriaAlertaDeAusenciaRetorno()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var hoje = new DateTime(2026, 6, 1);
        context.Consultas.Add(new Consulta
        {
            PetId = PetSeedId,
            ClinicaId = 1,
            Status = StatusConsulta.Realizada,
            DataConsulta = hoje.AddDays(-200)
        });
        await context.SaveChangesAsync();

        var clock = CriarClockFixo(hoje);
        var service = new AlertaService(context, clock.Object);

        // Act
        await service.GerarAlertasParaPetAsync(PetSeedId);

        // Assert
        var alertas = await context.Alertas.Where(a => a.PetId == PetSeedId).ToListAsync();
        Assert.Contains(alertas, a => a.Tipo == TipoAlerta.AusenciaRetorno);
    }

    [Fact]
    public async Task GerarAlertasParaPetAsync_ConsultaRecenteDentroDoPrazo_NaoCriaAlertaDeAusenciaRetorno()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var hoje = new DateTime(2026, 6, 1);
        context.Consultas.Add(new Consulta
        {
            PetId = PetSeedId,
            ClinicaId = 1,
            Status = StatusConsulta.Realizada,
            DataConsulta = hoje.AddDays(-30)
        });
        await context.SaveChangesAsync();

        var clock = CriarClockFixo(hoje);
        var service = new AlertaService(context, clock.Object);

        // Act
        await service.GerarAlertasParaPetAsync(PetSeedId);

        // Assert
        var totalAlertas = await context.Alertas.CountAsync(a => a.PetId == PetSeedId);
        Assert.Equal(0, totalAlertas);
    }

    [Fact]
    public async Task GerarAlertasGlobalAsync_BaseComPetsElegiveis_GeraAlertasParaTodosOsPets()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var hoje = new DateTime(2026, 6, 1);
        context.Vacinas.Add(new Vacina
        {
            PetId = 1,
            Nome = "Antirrábica",
            DataAplicacao = hoje.AddYears(-1),
            ProximaDose = hoje.AddDays(3)
        });
        context.Vacinas.Add(new Vacina
        {
            PetId = 2,
            Nome = "V10",
            DataAplicacao = hoje.AddYears(-1),
            ProximaDose = hoje.AddDays(3)
        });
        await context.SaveChangesAsync();

        var clock = CriarClockFixo(hoje);
        var service = new AlertaService(context, clock.Object);

        // Act
        await service.GerarAlertasGlobalAsync();

        // Assert
        var petsComAlerta = await context.Alertas.Select(a => a.PetId).Distinct().ToListAsync();
        Assert.Contains(1, petsComAlerta);
        Assert.Contains(2, petsComAlerta);
    }
}

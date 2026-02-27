using AgroSolutions.Common.Domain;
using AgroSolutions.SensorIngestion.Domain.Entities;
using FluentAssertions;

namespace SensorIngestion.UnitTests.Domain;

public class SensorReadingTests
{
    private readonly Guid _plotId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateReading()
    {
        var reading = SensorReading.Create(_plotId, 45.5, 28.3, 12.0);

        reading.PlotId.Should().Be(_plotId);
        reading.SoilMoisture.Should().Be(45.5);
        reading.Temperature.Should().Be(28.3);
        reading.Precipitation.Should().Be(12.0);
        reading.ReadingTimestamp.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithCustomTimestamp_ShouldUseIt()
    {
        var timestamp = new DateTime(2025, 6, 15, 10, 30, 0, DateTimeKind.Utc);
        var reading = SensorReading.Create(_plotId, 50, 25, 0, timestamp);

        reading.ReadingTimestamp.Should().Be(timestamp);
    }

    [Fact]
    public void Create_WithEmptyPlotId_ShouldThrow()
    {
        var act = () => SensorReading.Create(Guid.Empty, 50, 25, 0);
        act.Should().Throw<DomainException>().WithMessage("*Talhão*");
    }

    [Fact]
    public void Create_WithMoistureAbove100_ShouldThrow()
    {
        var act = () => SensorReading.Create(_plotId, 101, 25, 0);
        act.Should().Throw<DomainException>().WithMessage("*Umidade*");
    }

    [Fact]
    public void Create_WithNegativeMoisture_ShouldThrow()
    {
        var act = () => SensorReading.Create(_plotId, -1, 25, 0);
        act.Should().Throw<DomainException>().WithMessage("*Umidade*");
    }

    [Fact]
    public void Create_WithTempAbove60_ShouldThrow()
    {
        var act = () => SensorReading.Create(_plotId, 50, 61, 0);
        act.Should().Throw<DomainException>().WithMessage("*Temperatura*");
    }

    [Fact]
    public void Create_WithTempBelowMinus50_ShouldThrow()
    {
        var act = () => SensorReading.Create(_plotId, 50, -51, 0);
        act.Should().Throw<DomainException>().WithMessage("*Temperatura*");
    }

    [Fact]
    public void Create_WithNegativePrecipitation_ShouldThrow()
    {
        var act = () => SensorReading.Create(_plotId, 50, 25, -1);
        act.Should().Throw<DomainException>().WithMessage("*Precipitação*");
    }

    [Fact]
    public void Create_WithBoundaryValues_ShouldSucceed()
    {
        var reading = SensorReading.Create(_plotId, 0, -50, 0);
        reading.SoilMoisture.Should().Be(0);
        reading.Temperature.Should().Be(-50);

        var reading2 = SensorReading.Create(_plotId, 100, 60, 500);
        reading2.SoilMoisture.Should().Be(100);
        reading2.Temperature.Should().Be(60);
    }
}

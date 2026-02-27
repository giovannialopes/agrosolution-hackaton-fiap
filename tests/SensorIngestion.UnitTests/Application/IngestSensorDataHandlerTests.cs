using AgroSolutions.MessageBus;
using AgroSolutions.MessageBus.Events;
using AgroSolutions.SensorIngestion.Application.Commands.IngestSensorData;
using AgroSolutions.SensorIngestion.Domain.Entities;
using AgroSolutions.SensorIngestion.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace SensorIngestion.UnitTests.Application;

public class IngestSensorDataHandlerTests
{
    private readonly Mock<ISensorReadingRepository> _repoMock;
    private readonly Mock<IEventPublisher> _publisherMock;
    private readonly Mock<ILogger<IngestSensorDataHandler>> _loggerMock;
    private readonly IngestSensorDataHandler _handler;

    public IngestSensorDataHandlerTests()
    {
        _repoMock = new Mock<ISensorReadingRepository>();
        _publisherMock = new Mock<IEventPublisher>();
        _loggerMock = new Mock<ILogger<IngestSensorDataHandler>>();
        _handler = new IngestSensorDataHandler(_repoMock.Object, _publisherMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldPersistAndPublish()
    {
        var plotId = Guid.NewGuid();
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new IngestSensorDataCommand(plotId, 45.5, 28.3, 12.0);
        var result = await _handler.Handle(command, CancellationToken.None);

        result.PlotId.Should().Be(plotId);
        result.SoilMoisture.Should().Be(45.5);
        result.Temperature.Should().Be(28.3);
        result.Precipitation.Should().Be(12.0);

        _repoMock.Verify(r => r.AddAsync(It.IsAny<SensorReading>(), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _publisherMock.Verify(p => p.PublishAsync(
            It.IsAny<SensorDataReceivedEvent>(),
            "sensor.data.received",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPublishFails_ShouldStillPersist()
    {
        var plotId = Guid.NewGuid();
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _publisherMock.Setup(p => p.PublishAsync(
                It.IsAny<SensorDataReceivedEvent>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("RabbitMQ down"));

        var command = new IngestSensorDataCommand(plotId, 50, 25, 0);
        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

using FluentValidation;

namespace AgroSolutions.SensorIngestion.Application.Commands.IngestSensorData;

public class IngestSensorDataValidator : AbstractValidator<IngestSensorDataCommand>
{
    public IngestSensorDataValidator()
    {
        RuleFor(x => x.PlotId)
            .NotEqual(Guid.Empty).WithMessage("Talhão é obrigatório.");

        RuleFor(x => x.SoilMoisture)
            .InclusiveBetween(0, 100).WithMessage("Umidade do solo deve estar entre 0% e 100%.");

        RuleFor(x => x.Temperature)
            .InclusiveBetween(-50, 60).WithMessage("Temperatura deve estar entre -50°C e 60°C.");

        RuleFor(x => x.Precipitation)
            .GreaterThanOrEqualTo(0).WithMessage("Precipitação não pode ser negativa.");
    }
}

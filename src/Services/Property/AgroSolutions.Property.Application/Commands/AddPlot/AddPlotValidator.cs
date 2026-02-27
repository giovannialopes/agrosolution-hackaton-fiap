using FluentValidation;

namespace AgroSolutions.Property.Application.Commands.AddPlot;

public class AddPlotValidator : AbstractValidator<AddPlotCommand>
{
    public AddPlotValidator()
    {
        RuleFor(x => x.PropertyId)
            .NotEqual(Guid.Empty).WithMessage("Propriedade é obrigatória.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome do talhão é obrigatório.")
            .MaximumLength(150);

        RuleFor(x => x.CropType)
            .NotEmpty().WithMessage("Tipo de cultura é obrigatório.")
            .MaximumLength(100);

        RuleFor(x => x.AreaHectares)
            .GreaterThan(0).WithMessage("Área deve ser maior que zero.");
    }
}

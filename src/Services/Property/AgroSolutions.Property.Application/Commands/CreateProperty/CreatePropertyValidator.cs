using FluentValidation;

namespace AgroSolutions.Property.Application.Commands.CreateProperty;

public class CreatePropertyValidator : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome da propriedade é obrigatório.")
            .MaximumLength(200);

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Localização é obrigatória.")
            .MaximumLength(500);

        RuleFor(x => x.TotalAreaHectares)
            .GreaterThan(0).WithMessage("Área total deve ser maior que zero.");

        RuleFor(x => x.OwnerId)
            .NotEqual(Guid.Empty).WithMessage("Proprietário é obrigatório.");
    }
}

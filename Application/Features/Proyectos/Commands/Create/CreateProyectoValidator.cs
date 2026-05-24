namespace Planificacion.Application.Features.Proyectos.Commands.Create;

using FluentValidation;

public class CreateProyectoValidator : AbstractValidator<CreateProyectoCommand>
{
    public CreateProyectoValidator()
    {
        // Nombre
        RuleFor(x => x.Nombre)
            .NotEmpty()
            .WithMessage("El nombre del proyecto es requerido")
            .MinimumLength(3)
            .WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(255)
            .WithMessage("El nombre no puede exceder 255 caracteres");

        // Descripción
        RuleFor(x => x.Descripcion)
            .MaximumLength(1000)
            .WithMessage("La descripción no puede exceder 1000 caracteres");

        // Fecha Inicio
        RuleFor(x => x.FechaInicio)
            .NotEmpty()
            .WithMessage("La fecha de inicio es requerida")
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("La fecha de inicio no puede ser en el pasado");

        // Fecha Fin
        RuleFor(x => x.FechaFin)
            .GreaterThan(x => x.FechaInicio)
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio")
            .When(x => x.FechaFin.HasValue);

        // Presupuesto
        RuleFor(x => x.Presupuesto)
            .GreaterThan(0)
            .WithMessage("El presupuesto debe ser mayor a 0")
            .LessThanOrEqualTo(999999999)
            .WithMessage("El presupuesto excede el límite permitido");

        // Responsable
        RuleFor(x => x.ResponsableId)
            .GreaterThan(0)
            .WithMessage("El ID del responsable es inválido");
    }
}

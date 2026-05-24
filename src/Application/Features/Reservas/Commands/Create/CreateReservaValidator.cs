using System;
using FluentValidation;

namespace PruebaTecnica.Application.Features.Reservas.Commands.Create;

public class CreateReservaValidator : AbstractValidator<CreateReservaCommand>
{
    public CreateReservaValidator()
    {
        RuleFor(x => x.AlojamientoId)
            .GreaterThan(0).WithMessage("Debe seleccionar un alojamiento.");

        RuleFor(x => x.FechaInicio)
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("La fecha de inicio no puede ser anterior a hoy.");

        RuleFor(x => x.FechaFin)
            .GreaterThan(x => x.FechaInicio).WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.NumeroPersonas)
            .GreaterThan(0).WithMessage("Debe ingresar al menos una persona.");

        RuleFor(x => x.HabitacionIds)
            .NotEmpty().WithMessage("Debe seleccionar al menos una habitación.");

        RuleFor(x => x.UsuarioId)
            .GreaterThan(0).WithMessage("Usuario no válido.");
    }
}

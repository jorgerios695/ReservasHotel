namespace PruebaTecnica.Application.Features.Auth.Validators;

using System;
using FluentValidation;
using PruebaTecnica.Application.Features.Auth.Dtos;

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email inválido")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El usuario es requerido")
            .MinimumLength(3).WithMessage("Mínimo 3 caracteres");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(2).WithMessage("Mínimo 2 caracteres");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es requerido")
            .MinimumLength(2).WithMessage("Mínimo 2 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(6).WithMessage("Mínimo 6 caracteres")
            .Matches(@"[A-Z]").WithMessage("Debe contener mayúsculas")
            .Matches(@"[0-9]").WithMessage("Debe contener números");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Las contraseñas no coinciden");
    }
}

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El usuario es requerido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida");
    }
}

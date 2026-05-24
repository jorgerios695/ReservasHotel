namespace PruebaTecnica.Application.Features.Auth.Commands.Register;

using System;
using MediatR;
using PruebaTecnica.Core.Results;
using PruebaTecnica.Application.Features.Auth.Dtos;

public class RegisterCommand : IRequest<Response<AuthResponseDto>>
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

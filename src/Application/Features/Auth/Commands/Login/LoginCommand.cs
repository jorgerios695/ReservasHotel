namespace PruebaTecnica.Application.Features.Auth.Commands.Login;

using System;
using MediatR;
using PruebaTecnica.Core.Results;
using PruebaTecnica.Application.Features.Auth.Dtos;

public class LoginCommand : IRequest<Response<AuthResponseDto>>
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

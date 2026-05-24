namespace PruebaTecnica.Application.Features.Auth.Commands.Register;

using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Core.Results;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Application.Features.Auth.Dtos;
using PruebaTecnica.Application.Common.Services;

public class RegisterHandler : IRequestHandler<RegisterCommand, Response<AuthResponseDto>>
{
    private readonly IAuthService _authService;

    public RegisterHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Response<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var dto = new RegisterDto
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserName = request.UserName,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword
        };

        var (success, message, data) = await _authService.RegisterAsync(dto);

        if (!success)
            throw new ConflictException(message);

        return Response<AuthResponseDto>.Ok(data, message, 201);
    }
}

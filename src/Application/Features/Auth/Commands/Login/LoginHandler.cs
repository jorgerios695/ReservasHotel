namespace PruebaTecnica.Application.Features.Auth.Commands.Login;

using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Core.Results;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Application.Features.Auth.Dtos;
using PruebaTecnica.Application.Common.Services;

public class LoginHandler : IRequestHandler<LoginCommand, Response<AuthResponseDto>>
{
    private readonly IAuthService _authService;

    public LoginHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Response<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var dto = new LoginDto
        {
            UserName = request.UserName,
            Password = request.Password
        };

        var (success, message, data) = await _authService.LoginAsync(dto);

        if (!success)
            throw new UnauthorizedException(message);

        return Response<AuthResponseDto>.Ok(data, message);
    }
}

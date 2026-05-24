using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, Response>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailService _emailService;

    public ForgotPasswordHandler(UserManager<AppUser> userManager, IEmailService emailService)
    {
        _userManager  = userManager;
        _emailService = emailService;
    }

    public async Task<Response> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        // No revelar si el email existe o no — respuesta siempre OK
        if (user is null || !user.IsActive)
            return Response.Ok("Si el correo está registrado, recibirás las instrucciones.");

        var token     = await _userManager.GeneratePasswordResetTokenAsync(user);
        var path      = $"/Auth/ResetPassword?email={Uri.EscapeDataString(request.Email)}&token={Uri.EscapeDataString(token)}";
        var resetLink = $"{request.BaseUrl.TrimEnd('/')}{path}";

        await _emailService.SendPasswordResetAsync(
            user.Email!, $"{user.FirstName} {user.LastName}", resetLink);

        return Response.Ok("Si el correo está registrado, recibirás las instrucciones.");
    }
}

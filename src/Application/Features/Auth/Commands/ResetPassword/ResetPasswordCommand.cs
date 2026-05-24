using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommand : IRequest<Response>
{
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

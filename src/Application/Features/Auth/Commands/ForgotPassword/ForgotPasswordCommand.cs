using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommand : IRequest<Response>
{
    public string Email { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
}

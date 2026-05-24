namespace PruebaTecnica.Application.Common.Services;

using System.Threading.Tasks;
using PruebaTecnica.Application.Features.Auth.Dtos;

public interface IAuthService
{
    Task<(bool Success, string Message, AuthResponseDto? Data)> RegisterAsync(RegisterDto request);
    Task<(bool Success, string Message, AuthResponseDto? Data)> LoginAsync(LoginDto request);
    Task LogoutAsync();
}

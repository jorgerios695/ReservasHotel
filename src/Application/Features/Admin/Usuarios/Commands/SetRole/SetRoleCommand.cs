using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Usuarios.Commands.SetRole;

public class SetRoleCommand : IRequest<Response<bool>>
{
    public int UsuarioId { get; set; }
    public string Role { get; set; } = string.Empty;
    public int CurrentUserId { get; set; }
}

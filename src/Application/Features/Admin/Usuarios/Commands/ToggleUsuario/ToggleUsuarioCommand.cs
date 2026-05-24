using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Usuarios.Commands.ToggleUsuario;

public class ToggleUsuarioCommand : IRequest<Response<bool>>
{
    public int UsuarioId { get; set; }
    public int CurrentUserId { get; set; }
}

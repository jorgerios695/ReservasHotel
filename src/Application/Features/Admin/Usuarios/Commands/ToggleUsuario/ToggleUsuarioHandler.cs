using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Usuarios.Commands.ToggleUsuario;

public class ToggleUsuarioHandler : IRequestHandler<ToggleUsuarioCommand, Response<bool>>
{
    private readonly UserManager<AppUser> _userManager;

    public ToggleUsuarioHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Response<bool>> Handle(ToggleUsuarioCommand request, CancellationToken cancellationToken)
    {
        if (request.UsuarioId == request.CurrentUserId)
            throw new AppValidationException("No puede desactivar su propia cuenta.");

        var user = await _userManager.FindByIdAsync(request.UsuarioId.ToString());
        if (user is null)
            throw new NotFoundException("Usuario", request.UsuarioId);

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        var message = user.IsActive ? "Usuario activado." : "Usuario desactivado.";
        return Response<bool>.Ok(user.IsActive, message);
    }
}

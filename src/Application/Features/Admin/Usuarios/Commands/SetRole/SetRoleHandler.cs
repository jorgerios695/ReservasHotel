using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Usuarios.Commands.SetRole;

public class SetRoleHandler : IRequestHandler<SetRoleCommand, Response<bool>>
{
    private readonly UserManager<AppUser> _userManager;

    public SetRoleHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Response<bool>> Handle(SetRoleCommand request, CancellationToken cancellationToken)
    {
        if (request.UsuarioId == request.CurrentUserId)
            throw new AppValidationException("No puede cambiar su propio rol.");

        var user = await _userManager.FindByIdAsync(request.UsuarioId.ToString());
        if (user is null)
            throw new NotFoundException("Usuario", request.UsuarioId);

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, request.Role);

        return Response<bool>.Ok(true, $"Rol actualizado a {request.Role}.");
    }
}

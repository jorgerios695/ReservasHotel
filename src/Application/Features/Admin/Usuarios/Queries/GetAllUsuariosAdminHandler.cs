using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Application.Features.Admin.Usuarios.Dtos;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Usuarios.Queries;

public class GetAllUsuariosAdminHandler
    : IRequestHandler<GetAllUsuariosAdminQuery, IReadOnlyList<UsuarioAdminDto>>
{
    private readonly UserManager<AppUser> _userManager;

    public GetAllUsuariosAdminHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<UsuarioAdminDto>> Handle(
        GetAllUsuariosAdminQuery request, CancellationToken cancellationToken)
    {
        var users = _userManager.Users.OrderBy(u => u.Email).ToList();

        var dtos = new List<UsuarioAdminDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            dtos.Add(new UsuarioAdminDto
            {
                Id        = user.Id,
                UserName  = user.UserName ?? string.Empty,
                Email     = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName  = user.LastName,
                IsActive  = user.IsActive,
                LastLogin = user.LastLogin,
                Roles     = roles.ToList()
            });
        }

        return dtos;
    }
}

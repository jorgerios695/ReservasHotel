using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Application.Features.Admin.Roles.Dtos;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Roles.Queries;

public class GetAllRolesAdminHandler : IRequestHandler<GetAllRolesAdminQuery, IReadOnlyList<RolAdminDto>>
{
    private readonly RoleManager<AppRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;

    public GetAllRolesAdminHandler(
        RoleManager<AppRole> roleManager,
        UserManager<AppUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<RolAdminDto>> Handle(
        GetAllRolesAdminQuery request, CancellationToken cancellationToken)
    {
        var roles = _roleManager.Roles.OrderBy(r => r.Name).ToList();

        var dtos = new List<RolAdminDto>();
        foreach (var rol in roles)
        {
            var usuarios = await _userManager.GetUsersInRoleAsync(rol.Name!);
            dtos.Add(new RolAdminDto
            {
                Id            = rol.Id,
                Nombre        = rol.Name!,
                Descripcion   = rol.Description,
                TotalUsuarios = usuarios.Count
            });
        }

        return dtos;
    }
}

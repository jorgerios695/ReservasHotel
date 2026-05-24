using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Application.Features.Admin.Roles.Dtos;

namespace PruebaTecnica.Application.Features.Admin.Roles.Queries;

public class GetAllRolesAdminQuery : IRequest<IReadOnlyList<RolAdminDto>>
{
}

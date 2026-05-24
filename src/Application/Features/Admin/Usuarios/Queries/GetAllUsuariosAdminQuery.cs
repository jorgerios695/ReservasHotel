using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Application.Features.Admin.Usuarios.Dtos;

namespace PruebaTecnica.Application.Features.Admin.Usuarios.Queries;

public class GetAllUsuariosAdminQuery : IRequest<IReadOnlyList<UsuarioAdminDto>>
{
}

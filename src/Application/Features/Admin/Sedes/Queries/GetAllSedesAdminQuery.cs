using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Queries;

public class GetAllSedesAdminQuery : IRequest<IReadOnlyList<Sede>>
{
}

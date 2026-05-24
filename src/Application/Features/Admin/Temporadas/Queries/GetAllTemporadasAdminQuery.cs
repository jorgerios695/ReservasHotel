using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Queries;

public class GetAllTemporadasAdminQuery : IRequest<IReadOnlyList<Temporada>>
{
}

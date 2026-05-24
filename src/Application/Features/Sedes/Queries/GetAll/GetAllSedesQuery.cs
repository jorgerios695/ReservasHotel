using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Application.Features.Sedes.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Sedes.Queries.GetAll;

public class GetAllSedesQuery : IRequest<Response<IEnumerable<SedeDto>>>
{
}

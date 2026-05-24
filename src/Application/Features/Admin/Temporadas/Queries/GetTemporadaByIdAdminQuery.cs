using MediatR;
using PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Update;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Queries;

public class GetTemporadaByIdAdminQuery : IRequest<UpdateTemporadaCommand>
{
    public int Id { get; set; }
}

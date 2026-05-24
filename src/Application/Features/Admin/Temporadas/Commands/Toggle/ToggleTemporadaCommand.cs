using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Toggle;

public class ToggleTemporadaCommand : IRequest<Response<bool>>
{
    public int Id { get; set; }
}

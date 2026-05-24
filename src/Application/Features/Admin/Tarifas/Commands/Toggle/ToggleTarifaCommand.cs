using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Toggle;

public class ToggleTarifaCommand : IRequest<Response<bool>>
{
    public int Id { get; set; }
}

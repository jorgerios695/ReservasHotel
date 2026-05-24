using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Update;

public class UpdateTarifaCommand : IRequest<Response<int>>
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public int AlojamientoId { get; set; }
    public int TemporadaId { get; set; }
    public int NumeroPersonasMin { get; set; }
    public int NumeroPersonasMax { get; set; }
    public decimal PrecioNoche { get; set; }
    public decimal PrecioPersonaAdicional { get; set; }
}

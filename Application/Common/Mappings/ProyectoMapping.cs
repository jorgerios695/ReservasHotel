namespace Planificacion.Application.Common.Mappings;

using Mapster;
using Planificacion.Core.Entities;
using Planificacion.Application.Features.Proyectos.Queries.GetAll;
using Planificacion.Application.Features.Proyectos.Commands.Create;

public static class ProyectoMapping
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<Proyecto, ProyectoDto>.NewConfig()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Nombre, src => src.Nombre)
            .Map(dest => dest.Descripcion, src => src.Descripcion)
            .Map(dest => dest.FechaInicio, src => src.FechaInicio)
            .Map(dest => dest.FechaFin, src => src.FechaFin)
            .Map(dest => dest.Estado, src => src.Estado)
            .Map(dest => dest.Presupuesto, src => src.Presupuesto)
            .Map(dest => dest.ResponsableId, src => src.ResponsableId)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt);

        TypeAdapterConfig<CreateProyectoCommand, Proyecto>.NewConfig()
            .Map(dest => dest.Nombre, src => src.Nombre)
            .Map(dest => dest.Descripcion, src => src.Descripcion)
            .Map(dest => dest.FechaInicio, src => src.FechaInicio)
            .Map(dest => dest.FechaFin, src => src.FechaFin)
            .Map(dest => dest.Presupuesto, src => src.Presupuesto)
            .Map(dest => dest.ResponsableId, src => src.ResponsableId);
    }
}

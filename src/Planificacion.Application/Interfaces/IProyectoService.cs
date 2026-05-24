namespace Planificacion.Application.Interfaces;

using Planificacion.Application.Dtos;

public interface IProyectoService
{
    Task<ProyectoDto?> GetProyectoByIdAsync(int id);
    Task<IEnumerable<ProyectoDto>> GetAllProyectosAsync();
    Task<ProyectoDto> CreateProyectoAsync(ProyectoDto proyectoDto);
    Task<ProyectoDto> UpdateProyectoAsync(int id, ProyectoDto proyectoDto);
    Task<bool> DeleteProyectoAsync(int id);
}

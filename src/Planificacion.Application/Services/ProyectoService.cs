namespace Planificacion.Application.Services;

using AutoMapper;
using Planificacion.Application.Dtos;
using Planificacion.Application.Interfaces;
using Planificacion.Core.Entities;
using Planificacion.Core.Interfaces;

public class ProyectoService : IProyectoService
{
    private readonly IRepository<Proyecto> _repository;
    private readonly IMapper _mapper;

    public ProyectoService(IRepository<Proyecto> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProyectoDto?> GetProyectoByIdAsync(int id)
    {
        var proyecto = await _repository.GetByIdAsync(id);
        return proyecto == null ? null : _mapper.Map<ProyectoDto>(proyecto);
    }

    public async Task<IEnumerable<ProyectoDto>> GetAllProyectosAsync()
    {
        var proyectos = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ProyectoDto>>(proyectos);
    }

    public async Task<ProyectoDto> CreateProyectoAsync(ProyectoDto proyectoDto)
    {
        var proyecto = _mapper.Map<Proyecto>(proyectoDto);
        await _repository.AddAsync(proyecto);
        await _repository.SaveChangesAsync();
        return _mapper.Map<ProyectoDto>(proyecto);
    }

    public async Task<ProyectoDto> UpdateProyectoAsync(int id, ProyectoDto proyectoDto)
    {
        var proyecto = await _repository.GetByIdAsync(id);
        if (proyecto == null)
            throw new KeyNotFoundException($"Proyecto con id {id} no encontrado");

        _mapper.Map(proyectoDto, proyecto);
        proyecto.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(proyecto);
        await _repository.SaveChangesAsync();
        return _mapper.Map<ProyectoDto>(proyecto);
    }

    public async Task<bool> DeleteProyectoAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}

namespace PruebaTecnica.Application.Common.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using PruebaTecnica.Core.Entities;


public interface IGenericRepository<T> where T : class, IEntity<int>
{
    // Lecturas (AsNoTracking) 

    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetAllAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken ct = default);

    Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    //  Proyecciones Mapster (SELECT solo columnas mapeadas)

    Task<TResult?> ProjectByIdAsync<TResult>(int id, CancellationToken ct = default);

    Task<IReadOnlyList<TResult>> ProjectAllAsync<TResult>(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken ct = default);

    //  Agregados 

    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    //  Escrituras + SaveChanges explícito (Unit of Work) 

    /// <summary>Agrega la entidad y guarda (SaveChanges interno). Devuelve la entidad con Id generado.</summary>
    Task<T> AddAsync(T entity, CancellationToken ct = default);

    /// <summary>Marca la entidad como modificada. Requiere SaveChangesAsync para persistir.</summary>
    void Update(T entity);

    /// <summary>Marca la entidad para eliminación. Requiere SaveChangesAsync para persistir.</summary>
    void Delete(T entity);

    /// <summary>Persiste todos los cambios pendientes del change tracker.</summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    //  Conveniencia atómica (carga + muta + guarda en una llamada) ─

    /// <summary>Actualiza la entidad y llama SaveChangesAsync inmediatamente.</summary>
    Task UpdateAsync(T entity, CancellationToken ct = default);

    /// <summary>Busca por id, elimina y llama SaveChangesAsync. No lanza si no existe.</summary>
    Task DeleteAsync(int id, CancellationToken ct = default);

    //  Bulk 

    /// <summary>Elimina todos los registros que satisfacen el predicado. Devuelve el nº de filas.</summary>
    Task<int> BulkDeleteAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    IAsyncEnumerable<T> StreamAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);

    //  IQueryable de escape ─

    IQueryable<T> AsReadQueryable();
    IQueryable<T> AsTrackingQueryable();
}

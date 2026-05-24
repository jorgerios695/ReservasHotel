namespace PruebaTecnica.Infrastructure.Persistence.Repositories;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Mapster;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Infrastructure.Persistence.Context;

public class GenericRepository<T> : IGenericRepository<T> where T : class, IEntity<int>
{
    protected readonly ReservasDbContext _context;
    protected readonly DbSet<T> _set;

    // Caché estático por tipo: construye el árbol de expresión x => x.Id == valor una sola vez
    private static readonly ConcurrentDictionary<Type, object> _idPredicateFactories = new();

    public GenericRepository(ReservasDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    //Lecturas (AsNoTracking) 

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _set.AsNoTracking()
                  .FirstOrDefaultAsync(BuildIdPredicate(id), ct)
                  .ConfigureAwait(false);

    public async Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken ct = default) =>
        await _set.AsNoTracking()
                  .FirstOrDefaultAsync(predicate, ct)
                  .ConfigureAwait(false);

    public async Task<IReadOnlyList<T>> GetAllAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken ct = default)
    {
        var q = WithPredicate(_set.AsNoTracking(), predicate);
        if (orderBy != null) q = orderBy(q);
        return await q.ToListAsync(ct).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken ct = default)
    {
        var baseQ = WithPredicate(_set.AsNoTracking(), predicate);
        var total = await baseQ.CountAsync(ct).ConfigureAwait(false);
        var ordered = orderBy != null ? orderBy(baseQ) : baseQ.OrderBy(x => x.Id);
        var items = await ordered.Skip((page - 1) * pageSize).Take(pageSize)
                                 .ToListAsync(ct).ConfigureAwait(false);
        return (items, total);
    }

    public async Task<IReadOnlyList<T>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var list = ids as IList<int> ?? ids.ToList();
        if (list.Count == 0) return Array.Empty<T>();
        return await _set.AsNoTracking()
                         .Where(x => list.Contains(x.Id))
                         .ToListAsync(ct).ConfigureAwait(false);
    }

    //Proyecciones Mapster 

    public async Task<TResult?> ProjectByIdAsync<TResult>(int id, CancellationToken ct = default) =>
        await _set.AsNoTracking()
                  .Where(BuildIdPredicate(id))
                  .ProjectToType<TResult>()
                  .FirstOrDefaultAsync(ct)
                  .ConfigureAwait(false);

    public async Task<IReadOnlyList<TResult>> ProjectAllAsync<TResult>(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken ct = default)
    {
        var q = WithPredicate(_set.AsNoTracking(), predicate);
        if (orderBy != null) q = orderBy(q);
        return await q.ProjectToType<TResult>()
                      .ToListAsync(ct).ConfigureAwait(false);
    }

    //Agregados

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default) =>
        predicate != null
            ? await _set.AsNoTracking().CountAsync(predicate, ct).ConfigureAwait(false)
            : await _set.AsNoTracking().CountAsync(ct).ConfigureAwait(false);

    public async Task<bool> AnyAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default) =>
        predicate != null
            ? await _set.AsNoTracking().AnyAsync(predicate, ct).ConfigureAwait(false)
            : await _set.AsNoTracking().AnyAsync(ct).ConfigureAwait(false);

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        await _set.AsNoTracking()
                  .AnyAsync(BuildIdPredicate(id), ct)
                  .ConfigureAwait(false);

    //Escrituras + SaveChanges explícito─

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        try
        {
            await _set.AddAsync(entity, ct).ConfigureAwait(false);
            await _context.SaveChangesAsync(ct).ConfigureAwait(false);
            return entity;
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException($"Error al guardar {typeof(T).Name}.", ex);
        }
    }

    public void Update(T entity) => _set.Update(entity);

    public void Delete(T entity) => _set.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct).ConfigureAwait(false);
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("Error al persistir los cambios en la base de datos.", ex);
        }
    }

    //Conveniencia atómica

    public async Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        try
        {
            _set.Update(entity);
            await _context.SaveChangesAsync(ct).ConfigureAwait(false);
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException($"Error al actualizar {typeof(T).Name}.", ex);
        }
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _set.FindAsync(new object[] { id }, ct).ConfigureAwait(false);
            if (entity == null) return;
            _set.Remove(entity);
            await _context.SaveChangesAsync(ct).ConfigureAwait(false);
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException($"Error al eliminar {typeof(T).Name} con ID {id}.", ex);
        }
    }

    //Bulk

    // EF Core 3.1 no tiene ExecuteDeleteAsync (EF Core 7+).
    // Carga los registros y hace RemoveRange + SaveChanges.
    public async Task<int> BulkDeleteAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        try
        {
            var entities = await _set.Where(predicate).ToListAsync(ct).ConfigureAwait(false);
            if (entities.Count == 0) return 0;
            _set.RemoveRange(entities);
            await _context.SaveChangesAsync(ct).ConfigureAwait(false);
            return entities.Count;
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException($"Error en eliminación masiva de {typeof(T).Name}.", ex);
        }
    }

    public IAsyncEnumerable<T> StreamAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        var q = WithPredicate(_set.AsNoTracking(), predicate);
        if (orderBy != null) q = orderBy(q);
        return q.AsAsyncEnumerable();
    }

    //IQueryable de escape ─

    public IQueryable<T> AsReadQueryable() => _set.AsNoTracking();
    public IQueryable<T> AsTrackingQueryable() => _set.AsTracking();

    //Helpers privados 

    private static IQueryable<T> WithPredicate(IQueryable<T> q, Expression<Func<T, bool>>? predicate) =>
        predicate != null ? q.Where(predicate) : q;

    /// <summary>
    /// Construye x => x.Id == id una sola vez por tipo y lo reutiliza desde caché.
    /// Evita construir el árbol de expresión en cada llamada.
    /// </summary>
    private static Expression<Func<T, bool>> BuildIdPredicate(int id)
    {
        var factory = (Func<int, Expression<Func<T, bool>>>)_idPredicateFactories.GetOrAdd(
            typeof(T),
            _ =>
            {
                var param  = Expression.Parameter(typeof(T), "x");
                var idProp = Expression.Property(param, nameof(IEntity<int>.Id));
                var idArg  = Expression.Parameter(typeof(int), "id");
                var equal  = Expression.Equal(idProp, idArg);
                return Expression.Lambda<Func<int, Expression<Func<T, bool>>>>(
                    Expression.Lambda<Func<T, bool>>(equal, param), idArg).Compile();
            });

        return factory(id);
    }
}

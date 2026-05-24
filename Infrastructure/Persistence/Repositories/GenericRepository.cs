namespace Planificacion.Infrastructure.Persistence.Repositories;

using Dapper;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Reflection;
using System.Text;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> GetByConditionAsync(string whereClause, DynamicParameters parameters);
    Task<int> InsertAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string spName, DynamicParameters parameters);
    Task<T?> ExecuteStoredProcedureScalarAsync(string spName, DynamicParameters parameters);
}

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly IDbConnection _connection;
    private readonly string _tableName;
    private readonly PropertyInfo[] _properties;
    private readonly string _insertQuery;
    private readonly string _updateQuery;
    private readonly string _selectAllQuery;

    public GenericRepository(IDbConnection connection)
    {
        _connection = connection;
        _tableName = GetTableName();
        _properties = typeof(T).GetProperties();
        _insertQuery = BuildInsertQuery();
        _updateQuery = BuildUpdateQuery();
        _selectAllQuery = $"SELECT * FROM {_tableName} WHERE IsActive = 1";
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        const string query = "SELECT * FROM @Table WHERE Id = @Id AND IsActive = 1";
        return await _connection.QueryFirstOrDefaultAsync<T>(
            query.Replace("@Table", _tableName),
            new { Id = id }
        );
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _connection.QueryAsync<T>(_selectAllQuery);
    }

    public async Task<IEnumerable<T>> GetByConditionAsync(string whereClause, DynamicParameters parameters)
    {
        var query = $"SELECT * FROM {_tableName} WHERE {whereClause} AND IsActive = 1";
        return await _connection.QueryAsync<T>(query, parameters);
    }

    public async Task<int> InsertAsync(T entity)
    {
        var result = await _connection.ExecuteAsync(_insertQuery, entity);

        // Obtener el ID generado
        var idQuery = $"SELECT CAST(SCOPE_IDENTITY() as int)";
        var id = await _connection.QuerySingleAsync<int>(idQuery);

        return id;
    }

    public async Task<bool> UpdateAsync(T entity)
    {
        var idProp = _properties.FirstOrDefault(p => p.Name == "Id");
        if (idProp == null) return false;

        var result = await _connection.ExecuteAsync(_updateQuery, entity);
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var query = $"UPDATE {_tableName} SET IsActive = 0 WHERE Id = @Id";
        var result = await _connection.ExecuteAsync(query, new { Id = id });
        return result > 0;
    }

    public async Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string spName, DynamicParameters parameters)
    {
        return await _connection.QueryAsync<T>(
            spName,
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<T?> ExecuteStoredProcedureScalarAsync(string spName, DynamicParameters parameters)
    {
        return await _connection.QueryFirstOrDefaultAsync<T>(
            spName,
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    private string GetTableName()
    {
        var type = typeof(T);
        var tableAttr = type.GetCustomAttribute<TableAttribute>();
        return tableAttr?.Name ?? type.Name;
    }

    private string BuildInsertQuery()
    {
        var insertableProps = _properties
            .Where(p => p.Name != "Id" && p.Name != "CreatedAt")
            .ToList();

        var columnNames = string.Join(", ", insertableProps.Select(p => p.Name));
        var paramNames = string.Join(", ", insertableProps.Select(p => $"@{p.Name}"));

        return $"INSERT INTO {_tableName} ({columnNames}) VALUES ({paramNames})";
    }

    private string BuildUpdateQuery()
    {
        var updatableProps = _properties
            .Where(p => p.Name != "Id" && p.Name != "CreatedAt" && p.Name != "IsActive")
            .ToList();

        var setClause = string.Join(", ", updatableProps.Select(p => $"{p.Name} = @{p.Name}"));

        return $"UPDATE {_tableName} SET {setClause}, UpdatedAt = GETUTCDATE() WHERE Id = @Id";
    }
}

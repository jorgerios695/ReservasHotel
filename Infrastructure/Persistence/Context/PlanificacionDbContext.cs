namespace Planificacion.Infrastructure.Persistence.Context;

using System.Data;
using System.Data.SqlClient;

public interface IPlanificacionDbContext
{
    IDbConnection GetConnection();
}

public class PlanificacionDbContext : IPlanificacionDbContext
{
    private readonly string _connectionString;

    public PlanificacionDbContext(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public IDbConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}

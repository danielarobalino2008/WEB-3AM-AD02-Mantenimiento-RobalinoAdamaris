using AutoServiceXYZ.Models;
using AutoServiceXYZ.Repositories.Interfaces;
using AutoServiceXYZ.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoServiceXYZ.Repositories;

public sealed class TipoMantenimientoRepository(SqlConnectionFactory connectionFactory) : ITipoMantenimientoRepository
{
    public async Task<IReadOnlyList<TipoMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento ORDER BY Nombre;";
        var result = new List<TipoMantenimiento>();
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new TipoMantenimiento
            {
                Id = reader.GetInt32(0), Nombre = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }
        return result;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Id = @Id) THEN 1 ELSE 0 END;";
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 1;
    }
}


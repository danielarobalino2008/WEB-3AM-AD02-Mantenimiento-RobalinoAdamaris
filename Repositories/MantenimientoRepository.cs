using AutoServiceXYZ.Models;
using AutoServiceXYZ.Repositories.Interfaces;
using AutoServiceXYZ.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoServiceXYZ.Repositories;

public sealed class MantenimientoRepository(SqlConnectionFactory connectionFactory) : IMantenimientoRepository
{
    private const string SelectSql = """
        SELECT m.Id, m.VehiculoId, v.Placa, m.TipoMantenimientoId, t.Nombre,
               m.Fecha, m.Hora, m.Kilometraje, m.Estado, m.Observaciones
        FROM dbo.Mantenimientos AS m
        INNER JOIN dbo.Vehiculos AS v ON v.Id = m.VehiculoId
        INNER JOIN dbo.TiposMantenimiento AS t ON t.Id = m.TipoMantenimientoId
        """;

    public async Task<IReadOnlyList<Mantenimiento>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = new List<Mantenimiento>();
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(SelectSql + " ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC;", connection);
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) result.Add(Map(reader));
        return result;
    }

    public async Task<Mantenimiento?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(SelectSql + " WHERE m.Id = @Id;", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> CreateAsync(Mantenimiento item, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.Mantenimientos
                (VehiculoId, TipoMantenimientoId, Fecha, Hora, Kilometraje, Estado, Observaciones)
            OUTPUT INSERTED.Id
            VALUES (@VehiculoId, @TipoMantenimientoId, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);
            """;
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        AddWriteParameters(command, item, includeState: true);
        await connection.OpenAsync(cancellationToken);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task<bool> UpdateAsync(Mantenimiento item, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Mantenimientos
            SET VehiculoId = @VehiculoId, TipoMantenimientoId = @TipoMantenimientoId,
                Fecha = @Fecha, Hora = @Hora, Kilometraje = @Kilometraje, Observaciones = @Observaciones
            WHERE Id = @Id;
            """;
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        AddWriteParameters(command, item, includeState: false);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = item.Id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    public async Task<bool> ChangeStateAsync(int id, string state, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id;";
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = state;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbo.Mantenimientos WHERE Id = @Id;";
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    private static Mantenimiento Map(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0), VehiculoId = reader.GetInt32(1), Placa = reader.GetString(2),
        TipoMantenimientoId = reader.GetInt32(3), TipoServicio = reader.GetString(4),
        Fecha = reader.GetDateTime(5), Hora = reader.GetTimeSpan(6), Kilometraje = reader.GetInt32(7),
        Estado = reader.GetString(8), Observaciones = reader.IsDBNull(9) ? null : reader.GetString(9)
    };

    private static void AddWriteParameters(SqlCommand command, Mantenimiento item, bool includeState)
    {
        command.Parameters.Add("@VehiculoId", SqlDbType.Int).Value = item.VehiculoId;
        command.Parameters.Add("@TipoMantenimientoId", SqlDbType.Int).Value = item.TipoMantenimientoId;
        command.Parameters.Add("@Fecha", SqlDbType.Date).Value = item.Fecha.Date;
        command.Parameters.Add("@Hora", SqlDbType.Time).Value = item.Hora;
        command.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = item.Kilometraje;
        command.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value = (object?)item.Observaciones ?? DBNull.Value;
        if (includeState) command.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = item.Estado;
    }
}

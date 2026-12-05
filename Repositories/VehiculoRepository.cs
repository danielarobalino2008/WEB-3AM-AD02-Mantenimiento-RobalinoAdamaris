using AutoServiceXYZ.Models;
using AutoServiceXYZ.Repositories.Interfaces;
using AutoServiceXYZ.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoServiceXYZ.Repositories;

public sealed class VehiculoRepository(SqlConnectionFactory connectionFactory) : IVehiculoRepository
{
    public async Task<IReadOnlyList<Vehiculo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT Id, Placa, Marca, Modelo, Anio FROM dbo.Vehiculos ORDER BY Placa;";
        var result = new List<Vehiculo>();
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new Vehiculo
            {
                Id = reader.GetInt32(0), Placa = reader.GetString(1), Marca = reader.GetString(2),
                Modelo = reader.GetString(3), Anio = reader.GetInt32(4)
            });
        }
        return result;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Id = @Id) THEN 1 ELSE 0 END;";
        await using var connection = connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 1;
    }
}


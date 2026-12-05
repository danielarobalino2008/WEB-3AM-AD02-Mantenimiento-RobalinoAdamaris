using Microsoft.Data.SqlClient;

namespace AutoServiceXYZ.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("AutoService")
        ?? throw new InvalidOperationException("Falta ConnectionStrings:AutoService en appsettings.json.");

    public SqlConnection Create() => new(_connectionString);
}


using Npgsql;

namespace TrilhaApiDesafio.Factory
{
public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);
}

}
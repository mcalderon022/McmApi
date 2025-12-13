using MySqlConnector;
using Microsoft.Extensions.Configuration;

namespace McmApi.Data;

public class Database
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public Database(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new Exception("Connection string not found.");
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}

using Dapper;
using McmApi.Data;
using McmApi.Models;
using MySqlConnector;

namespace McmApi.Services;

public class ExamenesService
{
    private readonly Database _db;

    public ExamenesService(Database database)
    {
        _db = database;
    }



    public async Task<IEnumerable<Examen>> GetAllAsync()
    {
        using var conn = _db.GetConnection();
        await conn.OpenAsync();
        return await conn.QueryAsync<Examen>("SELECT * FROM texamenes");
    }

    public async Task<Examen?> GetByIdAsync(int id)
    {
        using var conn = _db.GetConnection();
        await conn.OpenAsync();
        return await conn.QueryFirstOrDefaultAsync<Examen>(
            "SELECT * FROM texamenes WHERE ExamenesId = @Id", new { Id = id });
    }







 

public async Task<int> CreateAsync(Examen examen)
{
    const string query = @"
        INSERT INTO texamenes (Nombre, CreadoPor, FechaCreacion)
        VALUES (@Nombre, @CreadoPor, @FechaCreacion);
        SELECT LAST_INSERT_ID();";

    try
    {
        using var connection = _db.GetConnection();
        return await connection.ExecuteScalarAsync<int>(query, examen);
    }
    catch (MySqlException ex) when (ex.Number == 1062)
    {
        // Duplicate key
        throw new ApplicationException("El nombre ya existe. Debe ser único.");
    }
}







public async Task<bool> UpdateAsync(Examen examen)
    {
        using var conn = _db.GetConnection();
        await conn.OpenAsync();
        var sql = @"UPDATE texamenes
                    SET Nombre = @Nombre,
                        CreadoPor = @CreadoPor,
                        FechaCreacion = @FechaCreacion
                    WHERE ExamenesId = @ExamenesId";
        var rows = await conn.ExecuteAsync(sql, examen);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = _db.GetConnection();
        await conn.OpenAsync();
        var sql = "DELETE FROM texamenes WHERE ExamenesId = @Id";
        var rows = await conn.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}

using Dapper;
using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;
using FlavorAnalytics.Infrastructure.Helpers;
using Microsoft.Data.SqlClient;

namespace FlavorAnalytics.Infrastructure.Repositories;

public class UnitRepository(string connectionString) : IUnitRepository
{
    public async Task<IEnumerable<Unit>> GetAllAsync()
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            SELECT u.*, ut.* 
            FROM FA.Units u
            INNER JOIN FA.UnitTypes ut on u.UnitTypeId = ut.Id
            ORDER BY u.Name
            """;
            return await connection.QueryAsync<Unit, UnitType, Unit>(
                sql,
                (unit, type) =>
                {
                    unit.Type = type;
                    return unit;
                });
        });
    }

    public async Task<Unit?> GetByIdAsync(int id)
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            SELECT * FROM FA.Units WHERE Id = @Id
            """;
            return await connection.QueryFirstOrDefaultAsync<Unit>(sql, new { Id = id });
        });
    }

    public async Task<int> AddAsync(Unit unit)
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            INSERT INTO FA.Units (Name, Abbreviation, ConversionFactorToBase) 
            VALUES (@Name, @Abbreviation, @ConversionFactorToBase);
            SELECT CAST(SCOPE_IDENTITY() as int);
            """;
            return await connection.ExecuteScalarAsync<int>(sql, unit);
        });
    }

    public async Task UpdateAsync(Unit unit)
    {
        await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            UPDATE FA.Units 
            SET Name = @Name, 
                Abbreviation = @Abbreviation, 
                ConversionFactorToBase = @ConversionFactorToBase 
            WHERE Id = @Id
            """;
            await connection.ExecuteAsync(sql, unit);
        });
    }

    public async Task DeleteAsync(int id)
    {
        await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            DELETE FROM FA.Units WHERE Id = @Id
            """;
            await connection.ExecuteAsync(sql, new { Id = id });
        });
    }
}
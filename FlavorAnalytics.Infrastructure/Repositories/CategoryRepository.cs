using Dapper;
using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;
using FlavorAnalytics.Infrastructure.Helpers;
using Microsoft.Data.SqlClient;

namespace FlavorAnalytics.Infrastructure.Repositories;

public class CategoryRepository(string connectionString) : ICategoryRepository
{
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            SELECT * FROM FA.Categories ORDER BY Name
            """;
            return await connection.QueryAsync<Category>(sql);
        });
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            SELECT * FROM FA.Categories WHERE Id = @Id
            """;
            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        });
    }

    public async Task<int> AddAsync(Category category)
    {
        return await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            INSERT INTO FA.Categories (Name) 
            VALUES (@Name);
            SELECT CAST(SCOPE_IDENTITY() as int);
            """;
            return await connection.ExecuteScalarAsync<int>(sql, category);
        });
    }

    public async Task UpdateAsync(Category category)
    {
        await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            UPDATE FA.Categories SET Name = @Name WHERE Id = @Id
            """;
            await connection.ExecuteAsync(sql, category);
        });
    }

    public async Task DeleteAsync(int id)
    {
        await RetryHelper.ExecuteWithRetryAsync(async () =>
        {
            using var connection = new SqlConnection(connectionString);
            var sql = """
            DELETE FROM FA.Categories WHERE Id = @Id
            """;
            await connection.ExecuteAsync(sql, new { Id = id });
        });
    }
}
using Dapper_API.Models;
using System.Data;
using Dapper;

namespace Dapper_API.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnection _connection;

    public UserRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<bool> CreateUserWithTransaction(User user)
    {
        using IDbTransaction transaction = _connection.BeginTransaction();
        try
        {
            const string sql = @"
                INSERT INTO Users (FirstName, LastName, Email, CreationDate)
                VALUES (@FirstName, @LastName, @Email, @CreationDate)
            ";

            await _connection.ExecuteAsync(sql, user, transaction);
            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            return false;
        }
    }

    public async Task<User?> GetUserAsync(Guid id)
    {
        const string sql = "SELECT * FROM Users WHERE Id = @Id";
        return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        const string sql = "SELECT * FROM Users";
        return await _connection.QueryAsync<User>(sql);
    }

    public async Task<Guid> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (FirstName, LastName, Email, CreationDate)
            VALUES (@FirstName, @LastName, @Email, @CreationDate);
            SELECT CAST(SCOPE_IDENTITY() as int)";

        return await _connection.ExecuteScalarAsync<Guid>(sql, user);
    }

    public async Task<bool> UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE Users 
            SET FirstName = @FirstName, LastName = @LastName, Email = @Email, UpdateDate = @UpdateDate
            WHERE Id = @Id";

        int affectedRows = await _connection.ExecuteAsync(sql, user);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        const string sql = "DELETE FROM Users WHERE Id = @Id";
        int affectedRows = await _connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<IEnumerable<User>> GetUsersFilter(string? firstName, string? lastName)
    {
        DynamicParameters parameters = new DynamicParameters();
        string sql = "SELECT * FROM Users WHERE 1=1";

        if (string.IsNullOrWhiteSpace(firstName) == false)
        {
            sql += " AND FirstName LIKE @FirstName";
            parameters.Add("FirstName", $"%{firstName}%");
        }

        if (string.IsNullOrWhiteSpace(lastName) == false)
        {
            sql += " AND LastName LIKE @LastName";
            parameters.Add("LastName", $"%{lastName}%");
        }

        return await _connection.QueryAsync<User>(sql, parameters);
    }


    /*
    public async Task<(User user, IEnumerable<Order> orders)> GetUserWithOrders(int userId)
    {
        using var multi = await _connection.QueryMultipleAsync(
            "SELECT * FROM Users WHERE Id = @Id; SELECT * FROM Orders WHERE UserId = @Id",
            new { Id = userId });

        var user = await multi.ReadFirstOrDefaultAsync<User>();
        var orders = await multi.ReadAsync<Order>();

        return (user, orders);
    }
    */
}

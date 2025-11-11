using Dapper_API.Models;

namespace Dapper_API.Repositories;

public interface IUserRepository
{
    Task<User?> GetUserAsync(Guid id);
    Task<IEnumerable<User>> GetUsersAsync();
    Task<Guid> CreateAsync(User user);
    Task<bool> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> CreateUserWithTransaction(User user);
    Task<IEnumerable<User>> GetUsersFilter(string? firstName, string? lastName);
}

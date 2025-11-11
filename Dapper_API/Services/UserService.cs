using Dapper_API.Models;
using Dapper_API.Repositories;

namespace Dapper_API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> GetUserAsync(Guid id) =>
        await _userRepository.GetUserAsync(id);

    public async Task<IEnumerable<User>> GetUsersAsync() =>
        await _userRepository.GetUsersAsync();

    public async Task<Guid> CreateUserAsync(User user)
    {
        user.CreationDate = DateTime.UtcNow;
        return await _userRepository.CreateAsync(user);
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        user.UpdateDate = DateTime.UtcNow;
        return await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> DeleteUserAsync(Guid id) =>
        await _userRepository.DeleteAsync(id);
}
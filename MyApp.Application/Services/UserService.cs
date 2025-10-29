using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;

namespace MyApp.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<User>> GetAllUsersAsync() => _repository.GetAllAsync();
    public Task<User?> GetUserByIdAsync(string id) => _repository.GetByIdAsync(id);

    public async Task AddUserAsync(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            throw new ArgumentException("Email cannot be empty.", nameof(user.Email));
        await _repository.AddAsync(user);
    }

    public Task UpdateUserAsync(User user) => _repository.UpdateAsync(user);
    public Task DeleteUserAsync(string id) => _repository.DeleteAsync(id);
}

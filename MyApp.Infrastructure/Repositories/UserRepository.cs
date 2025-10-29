using MongoDB.Driver;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;
using MyApp.Infrastructure.Database;

namespace MyApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;

    public UserRepository(MongoContext context)
    {
        _users = context.Users;
    }

    public async Task<IEnumerable<User>> GetAllAsync() =>
        await _users.Find(_ => true).ToListAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await _users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public Task AddAsync(User user) => _users.InsertOneAsync(user);
    public Task UpdateAsync(User user) => _users.ReplaceOneAsync(u => u.Id == user.Id, user);
    public Task DeleteAsync(string id) => _users.DeleteOneAsync(u => u.Id == id);
}

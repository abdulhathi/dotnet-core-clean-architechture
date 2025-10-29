using MongoDB.Driver;
using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Database;

public class MongoContext
{
    private readonly IMongoDatabase _database;
    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");

    public MongoContext(MongoDbSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }
}

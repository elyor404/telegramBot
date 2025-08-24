using System.Text.Json;
using Telegram.Entity;
using Telegram.Repositories.Abstraction;

namespace Telegram.Repositories;

public class BotRepository() : IBotRepository
{
    private readonly string filePath = "users.json";

    public Task AddUser(UserEntity entity, CancellationToken cancellationToken = default)
    {
        var users = GetAllUsers(cancellationToken);

        if (!users.Any(u => u.UserId == entity.UserId))
        {
            users.Add(entity);
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        return Task.CompletedTask;
    }

    public List<UserEntity> GetAllUsers(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            return [];

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<UserEntity>>(json) ?? [];
    }

    public bool IsUserExist(long userId, CancellationToken cancellationToken = default)
    {
        var users = GetAllUsers(cancellationToken);
        return users.Any(u => u.UserId == userId);
    }
}

using Telegram.Entity;

namespace Telegram.Repositories.Abstraction;

public interface IBotRepository
{
    Task AddUser(UserEntity entity, CancellationToken cancellationToken = default);
    List<UserEntity> GetAllUsers(CancellationToken cancellationToken = default);
    bool IsUserExist(long userId, CancellationToken cancellationToken = default);
}

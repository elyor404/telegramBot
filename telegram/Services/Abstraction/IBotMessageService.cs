using Telegram.Bot;
using Telegram.Bot.Types;

namespace Telegram.Services.Abstraction;

public interface IBotMessageService
{
    public Task CommunicateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken);
}
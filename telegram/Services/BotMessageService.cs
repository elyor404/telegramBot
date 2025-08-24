using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Entity;
using Telegram.Repositories.Abstraction;
using Telegram.Services.Abstraction;

namespace Telegram.Services;

public class BotMessageService(IBotRepository repository,ILogger<BotMessageService> logger) : IBotMessageService
{
    public async Task CommunicateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        logger.LogInformation("{name} started using bot", update.Message!.From!.FirstName);
        if (update.Message is null || string.IsNullOrWhiteSpace(update.Message.Text))
            return;

        if (update.Message!.Text!.Trim().ToLower() is "/start"
                    && repository.IsUserExist(update.Message.From!.Id, cancellationToken) is false)
        {
            await repository.AddUser(new UserEntity()
            {
                UserId = update.Message.From!.Id,
                Username = update.Message.From.Username
                           ?? update.Message.From.FirstName
                           ?? update.Message.From.LastName
                           ?? string.Empty
            },
            cancellationToken);

            await botClient.SendMessage(
                chatId: update.Message.From.Id,
                text: "Registred successfully",
                cancellationToken: cancellationToken
            );
        }
    }  
}
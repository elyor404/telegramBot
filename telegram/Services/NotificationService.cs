using Quartz;
using Telegram.Bot;
using Telegram.Repositories.Abstraction;

namespace Telegram.Services;

public class NotificationService(
    ITelegramBotClient botClient,
    IBotRepository repository
    ) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var allUsers = repository.GetAllUsers(context.CancellationToken);

        foreach (var user in allUsers)
        {
            await botClient.SendMessage(
                chatId: user.UserId,
                text: "Good evening",
                cancellationToken: context.CancellationToken
            );
        }
    }
}
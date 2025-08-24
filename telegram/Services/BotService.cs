using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace Telegram.Services;

public class BotService(
    ITelegramBotClient botClient,
    ILogger<BotService> logger,
    IUpdateHandler handler) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var me = await botClient.GetMe(cancellationToken);
        logger.LogInformation("{bot} started successfully", me.FirstName ?? me.Username ?? me.Id.ToString());
        
        botClient.StartReceiving(
            handler,
            new ReceiverOptions
            {
                DropPendingUpdates = true,
                AllowedUpdates = [UpdateType.Message]
            },
            cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("{service} is exiting", nameof(BotService));
        return Task.CompletedTask;
    }
}
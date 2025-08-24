using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Repositories;
using Telegram.Repositories.Abstraction;
using Telegram.Services;
using Telegram.Services.Abstraction;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddSingleton<ITelegramBotClient, TelegramBotClient>(sp =>
    new TelegramBotClient(builder.Configuration["Bot:Token"]
        ?? throw new ArgumentException("Telegram bot token is not configured")));

builder.Services.AddHostedService<BotService>();
builder.Services.AddScoped<IUpdateHandler, UpdateHandler>();
builder.Services.AddScoped<IBotMessageService, BotMessageService>();
builder.Services.AddScoped<IBotRepository, BotRepository>();

builder.Services.AddQuartz(q =>
{
    // Register NotificationService job
    var jobKey = new JobKey("NotificationServiceJob");
    q.AddJob<NotificationService>(opts => opts.WithIdentity(jobKey));

    // Trigger job to run every day at 8 AM
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("NotificationService-trigger")
        .WithCronSchedule("0 17 22 * * ?"));
});

// Run Quartz as hosted service
builder.Services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);

var app = builder.Build();

app.Run();

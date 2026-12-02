using BCookieSubs.Shared.Database.Entities;
using BCookieSubs.Shared.Database.Enums;
using BCookieSubs.Shared.Repositories;
using BCookieSubs.Shared.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BCookieSubs.Worker.Workers;

// Periodically hides subtitles that have sat Completed in the queue longer
// than the configured number of days (0 disables). Translated page unaffected.
public class AutoHideHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<AutoHideHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan FirstRunDelay = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan SweepInterval = TimeSpan.FromHours(6);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(FirstRunDelay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await SweepAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception e)
                {
                    logger.LogWarning(e, "Auto-hide sweep failed");
                }

                try
                {
                    await Task.Delay(SweepInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }
    }

    private async Task SweepAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var configService = scope.ServiceProvider.GetRequiredService<ConfigService>();
        var subtitles = scope.ServiceProvider.GetRequiredService<SubtitleRepository>();
        var logs = scope.ServiceProvider.GetRequiredService<ApplicationLogRepository>();

        var config = await configService.GetAsync(ct);
        var days = config?.AutoHideCompletedDays ?? 0;
        if (config == null || days <= 0) return;

        var hidden = await subtitles.HideStaleCompletedAsync(days, ct);
        if (hidden == 0) return;

        logger.LogInformation("Auto-hid {Count} completed subtitle(s) finished more than {Days} days ago",
            hidden, days);
        try
        {
            await logs.AddAsync(new ApplicationLog
            {
                Level = LogLevelKind.Info,
                Type = "subtitleAutoHide",
                EntityType = "subtitle",
                Message = $"Auto-hid {hidden} completed subtitle(s) finished more than {days} days ago",
                CreatedAt = DateTime.UtcNow,
            }, ct);
        }
        catch (Exception)
        {
        }
    }
}

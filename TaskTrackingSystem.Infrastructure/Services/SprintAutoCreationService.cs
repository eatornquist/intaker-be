using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskTrackingSystem.Application.Common;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Infrastructure.Services;

public class SprintAutoCreationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SprintAutoCreationService> _logger;
    private readonly SprintAutoCreationSettings _settings;

    public SprintAutoCreationService(
        IServiceScopeFactory scopeFactory,
        ILogger<SprintAutoCreationService> logger,
        IOptions<SprintAutoCreationSettings> settings)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Sprint auto-creation service started. Check interval: {Hours}h, duration: {Days}d.",
            _settings.CheckIntervalHours, _settings.DefaultDurationDays);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(_settings.CheckIntervalHours));

        // Run immediately on startup, then on each interval tick.
        do
        {
            await RunAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        // BackgroundService is a singleton — repositories are scoped, so we open a fresh scope per run.
        await using var scope = _scopeFactory.CreateAsyncScope();
        var sprintRepository = scope.ServiceProvider.GetRequiredService<ISprintRepository>();
        var unitOfWork       = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var cacheService     = scope.ServiceProvider.GetRequiredService<ICacheService>();

        try
        {
            var sprintsNeedingFollowUp =
                await sprintRepository.GetLatestSprintsForTeamsNeedingAutoCreationAsync(cancellationToken);

            if (sprintsNeedingFollowUp.Count == 0)
            {
                _logger.LogDebug("Sprint auto-creation: no teams require a new sprint.");
                return;
            }

            foreach (var lastSprint in sprintsNeedingFollowUp)
            {
                var teamId = lastSprint.TeamId;
                var prefix = lastSprint.Team.SprintPrefix ?? "Sprint";

                var existingCount = await sprintRepository.CountByTeamIdAsync(teamId, cancellationToken);
                var nextNumber    = existingCount + 1;

                var startDate = lastSprint.EndDate.AddDays(1);
                var endDate   = startDate.AddDays(_settings.DefaultDurationDays);

                var newSprint = new Sprint
                {
                    Id        = Guid.NewGuid(),
                    Name      = $"{prefix} {nextNumber}",
                    Goals     = string.Empty,
                    StartDate = startDate,
                    EndDate   = endDate,
                    TeamId    = teamId
                };

                await sprintRepository.AddAsync(newSprint, cancellationToken);

                _logger.LogInformation(
                    "Auto-created sprint '{Name}' for team {TeamId} ({Start:yyyy-MM-dd} → {End:yyyy-MM-dd}).",
                    newSprint.Name, teamId, startDate, endDate);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // Invalidate cache for all affected teams.
            await Task.WhenAll(sprintsNeedingFollowUp.Select(s =>
                cacheService.RemoveAsync(CacheKeys.SprintsByTeam(s.TeamId), cancellationToken)));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Sprint auto-creation encountered an unexpected error.");
        }
    }
}

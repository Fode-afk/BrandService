using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BrandService.Infrastructure.Observability;

public sealed class ActiveBrandsMetricCollector(
    IServiceScopeFactory scopeFactory,
    IBrandMetrics metrics,
    ILogger<ActiveBrandsMetricCollector> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var context = scope.ServiceProvider
                    .GetRequiredService<IAppDbContext>();

                var count = await context.Brands
                    .CountAsync(c => c.IsActive, cancellationToken);

                metrics.SetActiveBrandsCount(count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to collect active categories count");
            }
        }
    }
}
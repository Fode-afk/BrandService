namespace BrandService.Infrastructure.BackgroundServices;

public sealed class SoftDeletedBrandsCleanupOptions
{
    public const string SectionName = "SoftDeletedBrandsCleanup";

    public TimeSpan Interval { get; init; } = TimeSpan.FromHours(6);
    public TimeSpan RetentionPeriod { get; init; } = TimeSpan.FromDays(30);
    public int BatchSize { get; init; } = 500;
}

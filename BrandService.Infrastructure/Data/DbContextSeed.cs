using BrandService.Infrastructure.Data.Seeds;

namespace BrandService.Infrastructure.Data;

internal static class DbContextSeed
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!context.Brands.Any())
            context.AddRange(BrandSeed.Data);

        await context.SaveChangesAsync();
    }
}
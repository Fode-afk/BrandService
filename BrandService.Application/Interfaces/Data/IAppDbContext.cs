using BrandService.Domain.Models;
using BrandService.Domain.Snapshots;
using Microsoft.EntityFrameworkCore;

namespace BrandService.Application.Interfaces.Data;

public interface IAppDbContext
{
    DbSet<Brand> Brands { get; }

    DbSet<VendorSnapshot> VendorSnapshots { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

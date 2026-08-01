using BrandService.Domain.Enums;

namespace BrandService.Domain.Abstractions;

public interface IBrandContext
{
    BrandStatus Status { get; }
}

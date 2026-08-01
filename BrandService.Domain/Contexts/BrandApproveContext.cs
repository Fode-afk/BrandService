using BrandService.Domain.Abstractions;
using BrandService.Domain.Enums;

namespace BrandService.Domain.Contexts;

public sealed record BrandApproveContext(BrandStatus Status) : IBrandContext;
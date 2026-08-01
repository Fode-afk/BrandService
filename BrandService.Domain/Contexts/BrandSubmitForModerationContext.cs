using BrandService.Domain.Abstractions;

namespace BrandService.Domain.Contexts;

public sealed record BrandSubmitForModerationContext(bool VendorIsActive) : IVendorContext;
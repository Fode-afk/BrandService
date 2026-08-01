using BrandService.Domain.Contexts;
using BrandService.Domain.Specifications.Base;
using BrandService.Domain.Specifications.Common;

namespace BrandService.Domain.Specifications.Brand;

public static class BrandSubmitForModerationSpecification
{
    public static readonly ISpecification<BrandSubmitForModerationContext> Spec =
       new VendorIsActiveSpec<BrandSubmitForModerationContext>();
}

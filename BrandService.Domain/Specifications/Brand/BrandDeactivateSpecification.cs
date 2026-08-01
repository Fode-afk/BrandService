using BrandService.Domain.Contexts;
using BrandService.Domain.Specifications.Base;
using BrandService.Domain.Specifications.Common;

namespace BrandService.Domain.Specifications.Brand;

public static class BrandDeactivateSpecification
{
    public static readonly ISpecification<BrandDeactivateContext> Spec =
     new BrandApproveSpec<BrandDeactivateContext>();
}

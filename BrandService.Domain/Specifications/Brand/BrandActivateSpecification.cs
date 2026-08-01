using BrandService.Domain.Contexts;
using BrandService.Domain.Enums;
using BrandService.Domain.Errors;
using BrandService.Domain.Specifications.Base;
using BrandService.Domain.Specifications.Common;

namespace BrandService.Domain.Specifications.Brand;

public static class BrandActivateSpecification
{
    public static readonly ISpecification<BrandActivateContext> Spec =
      new BrandApproveSpec<BrandActivateContext>()
         .And(Specification<BrandActivateContext>.Create(
                 ctx => ctx.Status != BrandStatus.Rejected,
                 BrandErrors.CannotActivateWhileRejected()));
}

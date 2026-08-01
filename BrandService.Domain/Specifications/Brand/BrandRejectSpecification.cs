using BrandService.Domain.Contexts;
using BrandService.Domain.Enums;
using BrandService.Domain.Errors;
using BrandService.Domain.Specifications.Base;
using BrandService.Domain.Specifications.Common;

namespace BrandService.Domain.Specifications.Brand;

public static class BrandRejectSpecification
{
    public static readonly ISpecification<BrandRejectContext> Spec =
        new BrandPendingModerationSpec<BrandRejectContext>()
           .And(Specification<BrandRejectContext>.Create(
                   ctx => ctx.Status != BrandStatus.Rejected,
                   BrandErrors.AlreadyRejected()));
}

using BrandService.Domain.Contexts;
using BrandService.Domain.Enums;
using BrandService.Domain.Errors;
using BrandService.Domain.Specifications.Base;
using BrandService.Domain.Specifications.Common;

namespace BrandService.Domain.Specifications.Brand;

public static class BrandApproveSpecification
{
    public static readonly ISpecification<BrandApproveContext> Spec =
        new BrandPendingModerationSpec<BrandApproveContext>()
           .And(Specification<BrandApproveContext>.Create(
                   ctx => ctx.Status != BrandStatus.Approved,
                   BrandErrors.AlreadyApproved()));
}

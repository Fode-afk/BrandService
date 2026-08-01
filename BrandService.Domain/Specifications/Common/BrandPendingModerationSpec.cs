using BrandService.Domain.Abstractions;
using BrandService.Domain.Enums;
using BrandService.Domain.Errors;
using BrandService.Domain.Specifications.Base;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Domain.Specifications.Common;

public sealed class BrandPendingModerationSpec<T> : Specification<T>
    where T : IBrandContext
{
    public override IResult IsSatisfiedBy(T candidate)
    {
        if (candidate.Status != BrandStatus.PendingModeration)
            return Fail(BrandErrors.NotPendingModeration());

        return Ok();
    }
}

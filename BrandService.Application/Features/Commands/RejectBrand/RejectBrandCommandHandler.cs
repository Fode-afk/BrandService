using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Contexts;
using BrandService.Domain.Errors;
using BrandService.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.RejectBrand;

public sealed class RejectBrandCommandHandler(
    IAppDbContext context,
    IBrandMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<RejectBrandCommand, IResult>
{
    public async Task<IResult> Handle(RejectBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await context.Brands.FirstOrDefaultAsync(b => b.Id == request.BrandId, cancellationToken);

        if (brand == null)
            return Fail(BrandErrors.NotFound());

        var rejectionReasonResult = RejectionReason.Create(request.RejectionReason);

        if (rejectionReasonResult.IsFailure)
            return rejectionReasonResult;

        var ctx = new BrandRejectContext(brand.Status);

        var result = brand.Reject(ctx, rejectionReasonResult.Value, timeProvider.GetUtcNow());

        if (result.IsFailure)
            return result;

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordBrandRejected();

        return Ok();
    }
}

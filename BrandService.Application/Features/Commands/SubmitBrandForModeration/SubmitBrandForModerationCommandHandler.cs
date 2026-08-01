using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Contexts;
using BrandService.Domain.Errors;
using BrandService.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.SubmitBrandForModeration;

public sealed class SubmitBrandForModerationCommandHandler(
    IAppDbContext context,
    IBrandMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<SubmitBrandForModerationCommand, IResult>
{
    public async Task<IResult> Handle(SubmitBrandForModerationCommand request, CancellationToken cancellationToken)
    {
        var vendorSnapshot = await context.VendorSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VendorId == request.SubmittedByVendorId, cancellationToken);

        if (vendorSnapshot == null)
            return Fail(VendorSnapshotErrors.NotFound());

        var buildResult = SubmitBrandForModerationDataBuilder.Build(request);
        if (buildResult.IsFailure)
            return buildResult;

        var data = buildResult.Value;

        var ctx = new BrandSubmitForModerationContext(vendorSnapshot.IsActive);

        var brandResult = Brand.SubmitForModeration(
            ctx,
            data,
            request.SubmittedByVendorId,
            timeProvider.GetUtcNow());

        if (brandResult.IsFailure)
            return brandResult;

        context.Brands.Add(brandResult.Value);

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordBrandSubmitedForModeration();

        return Ok();
    }
}

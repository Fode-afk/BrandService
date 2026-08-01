using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Enums;
using BrandService.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.UpdateBrandInfo;

public sealed class UpdateBrandInfoCommandHandler(
    IAppDbContext context,
    IBrandMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<UpdateBrandInfoCommand, IResult>
{
    public async Task<IResult> Handle(UpdateBrandInfoCommand request, CancellationToken cancellationToken)
    {
        var brand = await context.Brands.FirstOrDefaultAsync(b => b.Id == request.BrandId, cancellationToken);

        if (brand is null)
            return Fail(BrandErrors.NotFound());

        var isOwnerEditingPending =
            brand.Status == BrandStatus.PendingModeration &&
            brand.SubmittedByVendorId == request.VendorId;

        var isModerator = request.ModeratorId.HasValue;

        if (!isOwnerEditingPending && !isModerator)
            return Fail(BrandErrors.NotAuthorizedToEdit());

        if (isOwnerEditingPending)
        {
            var vendorSnapshot = await context.VendorSnapshots
                .FirstOrDefaultAsync(v => v.VendorId == request.VendorId, cancellationToken);

            if (vendorSnapshot == null)
                return Fail(VendorSnapshotErrors.NotFound());

            if (!vendorSnapshot.IsActive)
                return Fail(VendorSnapshotErrors.CannotModify());
        }

        var buildResult = UpdateBrandInfoDataBuilder.Build(request);
        if (buildResult.IsFailure)
            return buildResult;

        var data = buildResult.Value;

        var result = brand.UpdateInfo(
            data,
            timeProvider.GetUtcNow());

        if (result.IsFailure)
            return result;

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordBrandUpdated();

        return Ok();
    }
}

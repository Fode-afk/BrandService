using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Contexts;
using BrandService.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.ApproveBrand;

public sealed class ApproveBrandCommandHandler(
    IAppDbContext context,
    IBrandMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<ApproveBrandCommand, IResult>
{
    public async Task<IResult> Handle(ApproveBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await context.Brands.FirstOrDefaultAsync(b => b.Id == request.BrandId, cancellationToken);

        if (brand == null)
            return Fail(BrandErrors.NotFound());

        var ctx = new BrandApproveContext(brand.Status);

        var result = brand.Approve(ctx, request.ModeratorId, timeProvider.GetUtcNow());

        if (result.IsFailure)
            return result;

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordBrandApproved();

        return Ok();
    }
}

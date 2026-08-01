using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Contexts;
using BrandService.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.DeactivateBrand;

public sealed class DeactivateBrandCommandhandler(
    IAppDbContext context,
    IBrandMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<DeactivateBrandCommand, IResult>
{
    public async Task<IResult> Handle(DeactivateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await context.Brands.FirstOrDefaultAsync(b => b.Id == request.BrandId, cancellationToken);

        if (brand == null)
            return Fail(BrandErrors.NotFound());

        var ctx = new BrandDeactivateContext(brand.Status);

        var result = brand.Deactivate(ctx, timeProvider.GetUtcNow());

        if (result.IsFailure)
            return result;

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordBrandDeactivated();

        return Ok();
    }
}

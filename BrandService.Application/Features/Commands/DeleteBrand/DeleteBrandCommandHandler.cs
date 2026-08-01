using BrandService.Application.Interfaces.Data;
using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.DeleteBrand;

public sealed class DeleteBrandCommandHandler(
    IAppDbContext context,
    IBrandMetrics metrics,
    TimeProvider timeProvider) : IRequestHandler<DeleteBrandCommand, IResult>
{
    public async Task<IResult> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await context.Brands.FirstOrDefaultAsync(b => b.Id == request.BrandId, cancellationToken);

        if (brand == null)
            return Fail(BrandErrors.NotFound());

        var result = brand.Delete(timeProvider.GetUtcNow());

        if (result.IsFailure)
            return result;

        await context.SaveChangesAsync(cancellationToken);

        metrics.RecordBrandDeleted();

        return Ok();
    }
}

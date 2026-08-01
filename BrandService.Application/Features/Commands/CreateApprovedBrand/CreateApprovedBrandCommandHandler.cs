using BrandService.Application.Interfaces.Data;
using BrandService.Domain.Models;
using MediatR;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.CreateApprovedBrand;

public sealed class CreateApprovedBrandCommandHandler(
    IAppDbContext context,
    TimeProvider timeProvider) : IRequestHandler<CreateApprovedBrandCommand, IResult>
{
    public async Task<IResult> Handle(CreateApprovedBrandCommand request, CancellationToken cancellationToken)
    {
        var buildResult = CreateApprovedBrandDataBuilder.Build(request);
        if (buildResult.IsFailure)
            return buildResult;

        var data = buildResult.Value;

        var brandResult = Brand.CreateApproved(
            data,
            request.ApprovedByModeratorId,
            timeProvider.GetUtcNow());

        if (brandResult.IsFailure)
            return brandResult;

        context.Brands.Add(brandResult.Value);

        await context.SaveChangesAsync(cancellationToken);

        return Ok();
    }
}

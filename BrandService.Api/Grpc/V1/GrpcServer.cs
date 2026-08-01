using BrandService.Api.Grpc.Mapping;
using BrandService.Api.Grpc.V1.Protos;
using BrandService.Application.Features.Commands.ActivateBrand;
using BrandService.Application.Features.Commands.ApproveBrand;
using BrandService.Application.Features.Commands.DeactivateBrand;
using BrandService.Application.Features.Commands.DeleteBrand;
using BrandService.Application.Features.Commands.RejectBrand;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using migApp.Shared.Grpc;

namespace BrandService.Api.Grpc.V1;

internal sealed class GrpcServer(IMediator mediator) : Protos.BrandService.BrandServiceBase
{
    public override async Task<Empty> SubmitBrandForModeration(SubmitBrandForModerationRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(request.ToSubmitCommand(), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> CreateApprovedBrand(CreateApprovedBrandRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(request.ToCreateCommand(), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> ApproveBrand(ApproveBrandRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(new ApproveBrandCommand(
            Guid.Parse(request.BrandId),
            Guid.Parse(request.ModeratorId)), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> RejectBrand(RejectBrandRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(new RejectBrandCommand(
            Guid.Parse(request.BrandId),
            request.RejectionReason), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> UpdateBrandInfo(UpdateBrandInfoRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(request.ToUpdateInfoCommand(), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> ActivateBrand(ActivateBrandRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(new ActivateBrandCommand(
            Guid.Parse(request.BrandId)), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> DeactivateBrand(DeactivateBrandRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(new DeactivateBrandCommand(
            Guid.Parse(request.BrandId)), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }

    public override async Task<Empty> DeleteBrand(DeleteBrandRequest request, ServerCallContext context)
    {
        var result = await mediator.Send(new DeleteBrandCommand(
            Guid.Parse(request.BrandId)), context.CancellationToken);
        result.ThrowIfFailure();
        return new Empty();
    }
}
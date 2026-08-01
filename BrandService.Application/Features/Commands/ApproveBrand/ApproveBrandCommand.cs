using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.ApproveBrand;

public sealed record ApproveBrandCommand(
    Guid BrandId,
    Guid ModeratorId) : IRequest<IResult>;
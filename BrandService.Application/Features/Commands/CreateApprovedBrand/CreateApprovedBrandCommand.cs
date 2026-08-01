using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.CreateApprovedBrand;

public sealed record CreateApprovedBrandCommand(
    Guid ApprovedByModeratorId,
    string Name,
    string Slug,
    string? Logo,
    string? Country,
    string? TrademarkNumber) : IRequest<IResult>;
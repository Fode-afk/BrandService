using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.SubmitBrandForModeration;

public sealed record SubmitBrandForModerationCommand(
    Guid SubmittedByVendorId,
    string Name,
    string Slug,
    string? Logo,
    string? Country,
    string? TrademarkNumber) : IRequest<IResult>;

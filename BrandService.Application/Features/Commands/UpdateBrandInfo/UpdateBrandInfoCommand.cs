using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.UpdateBrandInfo;

public sealed record UpdateBrandInfoCommand(
    Guid BrandId,
    Guid? VendorId,
    Guid? ModeratorId,
    string Name,
    string Slug,
    string? Logo,
    string? Country,
    string? TrademarkNumber) : IRequest<IResult>;
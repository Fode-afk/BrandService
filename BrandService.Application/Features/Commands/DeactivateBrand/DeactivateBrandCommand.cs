using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.DeactivateBrand;

public sealed record DeactivateBrandCommand(Guid BrandId) : IRequest<IResult>;
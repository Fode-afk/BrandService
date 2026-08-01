using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.ActivateBrand;

public sealed record ActivateBrandCommand(Guid BrandId) : IRequest<IResult>;
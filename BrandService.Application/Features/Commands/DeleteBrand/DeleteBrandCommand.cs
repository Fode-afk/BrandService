using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.DeleteBrand;

public sealed record DeleteBrandCommand(Guid BrandId) : IRequest<IResult>;

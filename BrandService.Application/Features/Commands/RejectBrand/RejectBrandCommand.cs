using MediatR;
using migApp.Shared.Results;

namespace BrandService.Application.Features.Commands.RejectBrand;

public sealed record RejectBrandCommand(
    Guid BrandId,
    string RejectionReason) : IRequest<IResult>;

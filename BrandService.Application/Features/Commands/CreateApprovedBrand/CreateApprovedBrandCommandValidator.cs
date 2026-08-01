using FluentValidation;

namespace BrandService.Application.Features.Commands.CreateApprovedBrand;

public sealed class CreateApprovedBrandCommandValidator : AbstractValidator<CreateApprovedBrandCommand>
{
    public CreateApprovedBrandCommandValidator()
    {

    }
}

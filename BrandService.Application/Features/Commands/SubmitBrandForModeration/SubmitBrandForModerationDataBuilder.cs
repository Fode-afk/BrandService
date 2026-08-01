using BrandService.Domain.RequestData;
using BrandService.Domain.ValueObjects;
using migApp.Shared.Domain.Errors;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Application.Features.Commands.SubmitBrandForModeration;

internal static class SubmitBrandForModerationDataBuilder
{
    public static IResult<SubmitBrandForModerationData> Build(SubmitBrandForModerationCommand request)
    {
        var errors = new List<Error>();

        var nameResult = BrandName.Create(request.Name);
        if (nameResult.IsFailure)
            errors.Add(nameResult.Error);

        var slugResult = Slug.Create(request.Slug);
        if (slugResult.IsFailure)
            errors.Add(slugResult.Error);

        ImageUrl? logoUrl = null;
        if (request.Logo != null)
        {
            var logoResult = ImageUrl.Create(request.Logo);
            if (logoResult.IsFailure)
                errors.Add(logoResult.Error);

            logoUrl = logoResult.Value;
        }

        CountryCode? country = null;
        if (request.Country != null)
        {
            var countryResult = CountryCode.Create(request.Country);
            if (countryResult.IsFailure)
                errors.Add(countryResult.Error);

            country = countryResult.Value;
        }

        TrademarkNumber? trademarkNumber = null;
        if (request.TrademarkNumber != null)
        {
            var trademarkNumberResult = TrademarkNumber.Create(request.TrademarkNumber);
            if (trademarkNumberResult.IsFailure)
                errors.Add(trademarkNumberResult.Error);

            trademarkNumber = trademarkNumberResult.Value;
        }

        if (errors.Count > 0)
            return Fail<SubmitBrandForModerationData>(Error.Validation(
                CommonErrorCodes.ValidationFailed,
                new Dictionary<string, object>
                {
                    ["Errors"] = errors.Select(e => e.Code).ToList()
                }));

        return Ok(
            new SubmitBrandForModerationData(
                nameResult.Value,
                slugResult.Value,
                logoUrl,
                country,
                trademarkNumber));
    }
}
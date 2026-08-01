using BrandService.Domain.ValueObjects;

namespace BrandService.Domain.RequestData;

public sealed record CreateApprovedBrandData(
    BrandName Name,
    Slug Slug,
    ImageUrl? Logo,
    CountryCode? Country,
    TrademarkNumber? TrademarkNumber);
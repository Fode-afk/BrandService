using BrandService.Domain.ValueObjects;

namespace BrandService.Domain.RequestData;

public sealed record UpdateBrandInfoData(
    BrandName Name,
    Slug Slug,
    ImageUrl? Logo,
    CountryCode? Country,
    TrademarkNumber? TrademarkNumber);
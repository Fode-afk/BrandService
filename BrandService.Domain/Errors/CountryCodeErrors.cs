using migApp.Shared.Results;

namespace BrandService.Domain.Errors;

public static class CountryCodeErrors
{
    public static Error NullOrEmpty() =>
        Error.InvalidArgument(CountryCodeErrorCodes.NullOrEmpty,
            "Country code cannot be null or empty.");

    public static Error InvalidFormat() =>
        Error.InvalidArgument(CountryCodeErrorCodes.InvalidFormat,
            "Country code must be a valid 2-letter ISO 3166-1 alpha-2 code.");
}

public static class CountryCodeErrorCodes
{
    public const string NullOrEmpty = "CountryCode.NullOrEmpty";
    public const string InvalidFormat = "CountryCode.InvalidFormat";
}

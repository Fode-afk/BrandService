using migApp.Shared.Results;

namespace BrandService.Domain.Errors;

public static class BrandNameErrors
{
    public static Error NullOrEmpty() => 
        Error.InvalidArgument(BrandNameErrorCodes.NullOrEmpty,
            "Brand name cannot be null or empty.");

    public static Error TooShort(int minLength) => 
        Error.InvalidArgument(BrandNameErrorCodes.TooShort,
            $"Brand name must be at least {minLength} characters long.");

    public static Error TooLong(int maxLength) =>
        Error.InvalidArgument(BrandNameErrorCodes.TooLong,
            $"Brand name must not exceed {maxLength} characters.");
}

public static class BrandNameErrorCodes
{
    public const string NullOrEmpty = "BrandName.NullOrEmpty";
    public const string TooShort = "BrandName.TooShort";
    public const string TooLong = "BrandName.TooLong";
}
using migApp.Shared.Results;

namespace BrandService.Domain.Errors;

public static class TrademarkNumberErrors
{
    public static Error NullOrEmpty() =>
        Error.InvalidArgument(TrademarkNumberErrorCodes.NullOrEmpty, 
            "Trademark number cannot be null or empty.");

    public static Error TooLong(int maxLength) =>
        Error.InvalidArgument(TrademarkNumberErrorCodes.TooLong,
            $"Trademark number must not exceed {maxLength} characters.");
}

public static class TrademarkNumberErrorCodes
{
    public const string NullOrEmpty = "TrademarkNumber.NullOrEmpty";
    public const string TooLong = "TrademarkNumber.TooLong";
}
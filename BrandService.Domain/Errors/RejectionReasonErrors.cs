using migApp.Shared.Results;

namespace BrandService.Domain.Errors;

public static class RejectionReasonErrors
{
    public static Error NullOrEmpty() =>
        Error.InvalidArgument(RejectionReasonErrorCodes.NullOrEmpty,
            "Rejection reason cannot be null or empty.");

    public static Error TooShort(int minLength) =>
       Error.InvalidArgument(BrandNameErrorCodes.TooShort,
           $"Rejection reason must be at least {minLength} characters long.");

    public static Error TooLong(int maxLength) =>
        Error.InvalidArgument(BrandNameErrorCodes.TooLong,
            $"Rejection reason must not exceed {maxLength} characters.");
}

public static class RejectionReasonErrorCodes
{
    public const string NullOrEmpty = "RejectionReason.NullOrEmpty";
    public const string TooShort = "RejectionReason.TooShort";
    public const string TooLong = "RejectionReason.TooLong";
}

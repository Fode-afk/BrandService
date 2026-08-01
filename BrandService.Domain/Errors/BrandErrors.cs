using migApp.Shared.Results;

namespace BrandService.Domain.Errors;

public static class BrandErrors
{
    public static Error NotFound() =>
        Error.NotFound(BrandErrorCodes.NotFound,
            "Brand was not found.");

    public static Error AlreadyExists() =>
        Error.AlreadyExists(BrandErrorCodes.AlreadyExists,
            "A brand with this name already exists.");

    public static Error AlreadyApproved() =>
        Error.InvalidArgument(BrandErrorCodes.AlreadyApproved,
            "Brand is already approved.");

    public static Error AlreadyRejected() =>
        Error.InvalidArgument(BrandErrorCodes.AlreadyRejected, 
            "Brand is already rejected.");

    public static Error NotPendingModeration() =>
        Error.InvalidArgument(BrandErrorCodes.NotPendingModeration,
            "Only brands pending moderation can be approved or rejected.");

    public static Error NotApproved() =>
        Error.InvalidArgument(BrandErrorCodes.NotApproved,
            "Only approved brands can be activated or deactivated.");

    public static Error CannotActivateWhileRejected() =>
        Error.InvalidArgument(BrandErrorCodes.CannotActivateWhileRejected,
            "A rejected brand cannot be activated.");

    public static Error NotAuthorizedToEdit() =>
        Error.Unauthenticated(BrandErrorCodes.NotAuthorizedToEdit,
            "You are not authorized to edit this brand.");
}

public static class BrandErrorCodes
{
    public const string NotFound = "Brand.NotFound";
    public const string AlreadyExists = "Brand.AlreadyExists";
    public const string AlreadyApproved = "Brand.AlreadyApproved";
    public const string AlreadyRejected = "Brand.AlreadyRejected";
    public const string NotPendingModeration = "Brand.NotPendingModeration";
    public const string NotApproved = "Brand.NotApproved";
    public const string CannotActivateWhileRejected = "Brand.CannotActivateWhileRejected";
    public const string NotAuthorizedToEdit = "Brand.NotAuthorizedToEdit";
}
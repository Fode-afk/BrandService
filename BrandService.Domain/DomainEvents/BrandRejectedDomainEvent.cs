using BrandService.Domain.Primitives;

namespace BrandService.Domain.DomainEvents;

public sealed record BrandRejectedDomainEvent(
    Guid BrandId,
    bool IsAssignable,
    long Version) : IDomainEvent;
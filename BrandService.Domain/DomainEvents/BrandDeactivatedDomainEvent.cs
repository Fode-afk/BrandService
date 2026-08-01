using BrandService.Domain.Primitives;

namespace BrandService.Domain.DomainEvents;

public sealed record BrandDeactivatedDomainEvent(
    Guid BrandId,
    bool IsAssignable,
    long Version) : IDomainEvent;

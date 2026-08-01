using BrandService.Domain.Primitives;

namespace BrandService.Domain.DomainEvents;

public sealed record BrandActivatedDomainEvent(
    Guid BrandId,
    bool IsAssignable,
    long Version) : IDomainEvent;

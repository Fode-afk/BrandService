using BrandService.Domain.Primitives;
using BrandService.Domain.ValueObjects;

namespace BrandService.Domain.DomainEvents;

public sealed record BrandCreatedDomainEvent(
    Guid BrandId,
    BrandName Name,
    Slug Slug,
    bool IsAssignable,
    long Version) : IDomainEvent;

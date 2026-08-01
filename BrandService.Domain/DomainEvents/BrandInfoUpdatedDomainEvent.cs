using BrandService.Domain.Primitives;
using BrandService.Domain.ValueObjects;

namespace BrandService.Domain.DomainEvents;

public sealed record BrandInfoUpdatedDomainEvent(
    Guid BrandId,
    BrandName Name,
    Slug Slug,
    long Version) : IDomainEvent;

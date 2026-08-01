using BrandService.Domain.Primitives;

namespace BrandService.Domain.DomainEvents;

public sealed record BrandDeletedDomainEvent(Guid BrandId) : IDomainEvent;
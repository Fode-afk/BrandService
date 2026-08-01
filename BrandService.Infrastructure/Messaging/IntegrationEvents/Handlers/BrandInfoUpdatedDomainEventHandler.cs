using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandInfoUpdatedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandInfoUpdatedDomainEvent>
{
    public async Task Handle(BrandInfoUpdatedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandInfoUpdatedIntegrationEvent(
            notification.BrandId,
            notification.Name,
            notification.Slug,
            notification.Version), cancellationToken);
}

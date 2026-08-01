using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandDeletedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandDeletedDomainEvent>
{
    public async Task Handle(BrandDeletedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandDeletedIntegrationEvent(notification.BrandId), cancellationToken);
}

using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandActivatedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandActivatedDomainEvent>
{
    public async Task Handle(BrandActivatedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandActivatedIntegrationEvent(
            notification.BrandId,
            notification.IsAssignable,
            notification.Version), cancellationToken);
}

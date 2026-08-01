using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandDeactivatedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandDeactivatedDomainEvent>
{
    public async Task Handle(BrandDeactivatedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandDeactivatedIntegrationEvent(
            notification.BrandId,
            notification.IsAssignable,
            notification.Version), cancellationToken);
}

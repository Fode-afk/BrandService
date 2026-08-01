using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandApprovedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandApprovedDomainEvent>
{
    public async Task Handle(BrandApprovedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandApprovedIntegrationEvent(
            notification.BrandId,
            notification.IsAssignable,
            notification.Version), cancellationToken);
}

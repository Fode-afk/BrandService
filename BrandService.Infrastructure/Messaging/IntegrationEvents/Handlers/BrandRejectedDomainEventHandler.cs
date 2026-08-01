using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandRejectedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandRejectedDomainEvent>
{
    public async Task Handle(BrandRejectedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandRejectedIntegrationEvent(
            notification.BrandId,
            notification.IsAssignable,
            notification.Version), cancellationToken);
}

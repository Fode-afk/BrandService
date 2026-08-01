using BrandService.Domain.DomainEvents;
using BrandService.Domain.Primitives;
using MassTransit;
using migApp.Shared.Messaging.IntegrationEvents.Brands;

namespace BrandService.Infrastructure.Messaging.IntegrationEvents.Handlers;

public sealed class BrandCreatedDomainEventHandler(IPublishEndpoint publish) : IPreCommitDomainEventHandler<BrandCreatedDomainEvent>
{
    public async Task Handle(BrandCreatedDomainEvent notification, CancellationToken cancellationToken) =>
        await publish.Publish(new BrandCreatedIntegrationEvent(
            notification.BrandId,
            notification.Name,
            notification.Slug,
            notification.IsAssignable,
            notification.Version), cancellationToken);
}

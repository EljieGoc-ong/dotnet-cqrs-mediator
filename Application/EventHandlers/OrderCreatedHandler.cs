using CqrsMediatorSample.Application.Events;
using CqrsMediatorSample.Infrastructure;
using MediatR;

namespace CqrsMediatorSample.Application.EventHandlers;

public sealed class OrderCreatedHandler : INotificationHandler<OrderCreated>
{
    private readonly OrderReadModel _readModel;

    public OrderCreatedHandler(OrderReadModel readModel)
    {
        _readModel = readModel;
    }

    public Task Handle(OrderCreated notification, CancellationToken cancellationToken)
    {
        var summary = new OrderSummary(notification.Id, notification.Customer, notification.Quantity);
        _readModel.Upsert(summary);
        return Task.CompletedTask;
    }
}

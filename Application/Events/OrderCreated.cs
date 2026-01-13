using MediatR;

namespace CqrsMediatorSample.Application.Events;

public sealed record OrderCreated(Guid Id, string Customer, int Quantity) : INotification;

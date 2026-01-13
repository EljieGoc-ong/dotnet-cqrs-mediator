using System.Collections.Concurrent;
using CqrsMediatorSample.Domain;

namespace CqrsMediatorSample.Infrastructure;

public sealed class OrderWriteRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public void Save(Order order) => _orders[order.Id] = order;

    public Order? Get(Guid id) => _orders.TryGetValue(id, out var order) ? order : null;
}

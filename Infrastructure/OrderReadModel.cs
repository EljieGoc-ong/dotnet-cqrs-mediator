using System.Collections.Concurrent;

namespace CqrsMediatorSample.Infrastructure;

public sealed record OrderSummary(Guid Id, string Customer, int Quantity);

public sealed class OrderReadModel
{
    private readonly ConcurrentDictionary<Guid, OrderSummary> _projections = new();

    public void Upsert(OrderSummary summary) => _projections[summary.Id] = summary;

    public bool TryGet(Guid id, out OrderSummary summary) => _projections.TryGetValue(id, out summary!);

    public IReadOnlyCollection<OrderSummary> All() => _projections.Values.ToArray();
}

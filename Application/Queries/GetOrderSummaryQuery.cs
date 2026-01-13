using CqrsMediatorSample.Infrastructure;
using MediatR;

namespace CqrsMediatorSample.Application.Queries;

public sealed record GetOrderSummaryQuery(Guid Id) : IRequest<OrderSummary>;

public sealed class GetOrderSummaryHandler : IRequestHandler<GetOrderSummaryQuery, OrderSummary>
{
    private readonly OrderReadModel _readModel;

    public GetOrderSummaryHandler(OrderReadModel readModel)
    {
        _readModel = readModel;
    }

    public Task<OrderSummary> Handle(GetOrderSummaryQuery request, CancellationToken cancellationToken)
    {
        if (_readModel.TryGet(request.Id, out var summary))
        {
            return Task.FromResult(summary);
        }

        throw new KeyNotFoundException("Order not found in read model (projection).");
    }
}

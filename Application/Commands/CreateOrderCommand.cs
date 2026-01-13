using CqrsMediatorSample.Application.Events;
using CqrsMediatorSample.Domain;
using CqrsMediatorSample.Infrastructure;
using MediatR;

namespace CqrsMediatorSample.Application.Commands;

public sealed record CreateOrderCommand(string Customer, int Quantity) : IRequest<Guid>;

public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly OrderWriteRepository _writeRepository;
    private readonly IMediator _mediator;

    public CreateOrderHandler(OrderWriteRepository writeRepository, IMediator mediator)
    {
        _writeRepository = writeRepository;
        _mediator = mediator;
    }

    public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Customer))
        {
            throw new ArgumentException("Customer is required", nameof(command.Customer));
        }

        if (command.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(command.Quantity));
        }

        var order = new Order(Guid.NewGuid(), command.Customer.Trim(), command.Quantity);

        _writeRepository.Save(order);

        await _mediator.Publish(new OrderCreated(order.Id, order.Customer, order.Quantity), cancellationToken);

        return order.Id;
    }
}

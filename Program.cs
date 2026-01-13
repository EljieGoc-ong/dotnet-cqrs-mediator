using CqrsMediatorSample.Application.Behaviors;
using CqrsMediatorSample.Application.Commands;
using CqrsMediatorSample.Application.Queries;
using CqrsMediatorSample.Infrastructure;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging(logging =>
{
    logging.SetMinimumLevel(LogLevel.Information);
    logging.AddSimpleConsole(options =>
    {
        options.SingleLine = true;
        options.TimestampFormat = "HH:mm:ss ";
    });
});

builder.Services.AddMediatR(typeof(Program).Assembly);
builder.Services.AddSingleton<OrderWriteRepository>();
builder.Services.AddSingleton<OrderReadModel>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

var host = builder.Build();
var mediator = host.Services.GetRequiredService<IMediator>();

Console.WriteLine("== CQRS + Mediator demo ==");

var orderId = await mediator.Send(new CreateOrderCommand("alice", 2));
var anotherOrderId = await mediator.Send(new CreateOrderCommand("bob", 1));

var first = await mediator.Send(new GetOrderSummaryQuery(orderId));
var second = await mediator.Send(new GetOrderSummaryQuery(anotherOrderId));

Console.WriteLine($"Order {first.Id} for {first.Customer} qty {first.Quantity}");
Console.WriteLine($"Order {second.Id} for {second.Customer} qty {second.Quantity}");

Console.WriteLine("Read model currently holds:");
foreach (var summary in host.Services.GetRequiredService<OrderReadModel>().All())
{
    Console.WriteLine($"- {summary.Id} :: {summary.Customer} ({summary.Quantity})");
}

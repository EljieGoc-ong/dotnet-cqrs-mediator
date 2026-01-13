namespace CqrsMediatorSample.Domain;

public sealed record Order(Guid Id, string Customer, int Quantity);

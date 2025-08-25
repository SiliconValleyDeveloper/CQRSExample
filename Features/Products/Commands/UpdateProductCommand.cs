using MediatR;

public record UpdateProductCommand(int Id, string Name, decimal Price, int Stock) : IRequest<bool>;

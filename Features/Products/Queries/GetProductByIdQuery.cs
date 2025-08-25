using CQRSExample.Features.Products;
using MediatR;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

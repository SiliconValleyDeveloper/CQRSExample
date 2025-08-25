using CQRSExample.Data;
using CQRSExample.Features.Products.Commands;
using CQRSExample.Models;
using MediatR;

public class ProductCommandHandlers :
    IRequestHandler<CreateProductCommand, int>,
    IRequestHandler<UpdateProductCommand, bool>,
    IRequestHandler<DeleteProductCommand, bool>
{
    private readonly AppDbContext _db;

    public ProductCommandHandlers(AppDbContext db) => _db = db;

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product { Name = request.Name, Price = request.Price, Stock = request.Stock };
        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);
        return product.Id;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _db.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        if (product is null) return false;

        product.Name = request.Name;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _db.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        if (product is null) return false;

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
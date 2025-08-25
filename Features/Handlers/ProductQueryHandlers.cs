using AutoMapper;
using AutoMapper.QueryableExtensions;
using CQRSExample.Data;
using CQRSExample.Features.Products;
using CQRSExample.Features.Products.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class ProductQueryHandlers :
    IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>,
    IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ProductQueryHandlers(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Products
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await _db.Products
            .Where(p => p.Id == request.Id)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
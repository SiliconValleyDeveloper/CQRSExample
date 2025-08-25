using AutoMapper;
using CQRSExample.Features.Products;
using CQRSExample.Models;

namespace CQRSExample;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}

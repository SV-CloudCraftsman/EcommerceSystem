using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateAsync(ProductDto dto)
    {
        var product = new Product(dto.Name, dto.Price, dto.Stock);

        await _repository.AddAsync(product);
        return product.Id;
    }

    public async Task<IEnumerable<object>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(p => new
        {
            p.Id,
            p.Name,
            p.Price,
            p.Stock
        });
    }
}
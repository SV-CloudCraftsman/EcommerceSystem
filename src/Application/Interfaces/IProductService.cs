using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<Guid> CreateAsync(ProductDto dto);
    Task<IEnumerable<object>> GetAllAsync();
}
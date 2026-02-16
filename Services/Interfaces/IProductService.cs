using SmartECommerceAPI.DTOs;

namespace SmartECommerceAPI.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(int page, int pageSize);
    Task AddAsync(CreateProductDto dto);
}
